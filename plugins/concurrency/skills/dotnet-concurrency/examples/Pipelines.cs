using System.Threading.Channels;
using Microsoft.Extensions.Hosting;

static partial class Lab
{
    static async Task BoundedParallelism()
    {
        const int limit = 3;
        int active = 0;
        int[] visits = new int[20];
        var saturated = Gate();
        var release = Gate();

        async ValueTask Process(int index, CancellationToken token)
        {
            int current = Interlocked.Increment(ref active);
            try
            {
                Check(current <= limit);
                if (current == limit) saturated.TrySetResult();
                await release.Task.WaitAsync(token);
                Interlocked.Increment(ref visits[index]);
            }
            finally { Interlocked.Decrement(ref active); }
        }

        var options = new ParallelOptions { MaxDegreeOfParallelism = limit };
        Task run = Parallel.ForEachAsync(Enumerable.Range(0, visits.Length), options, Process);
        await Task.WhenAny(saturated.Task, run);
        release.SetResult();
        await run;
        Check(saturated.Task.IsCompleted && active == 0 && visits.All(n => n == 1));
    }

    static async Task StrandedWriters()
    {
        var queue = Channel.CreateBounded<int>(1);
        var crash = Gate();
        var failure = new IOException();
        async Task Consume()
        {
            Check(await queue.Reader.ReadAsync() == 0);
            await crash.Task;
            throw failure;
        }

        await queue.Writer.WriteAsync(0);
        Task consumer = Consume(); // Owns 0. No other reader will free space.
        await queue.Writer.WriteAsync(1);
        Task a = queue.Writer.WriteAsync(2).AsTask();
        Task b = queue.Writer.WriteAsync(3).AsTask();
        crash.SetResult();
        Check(await Expect<IOException>(consumer) == failure);
        Check(!a.IsCompleted && !b.IsCompleted);

        // Supervisor closes admission before joining writers or waiting for completion.
        Check(queue.Writer.TryComplete(failure));
        var errors = await Task.WhenAll(Expect<ChannelClosedException>(a), Expect<ChannelClosedException>(b));
        Check(errors.All(error => error.InnerException == failure));
        Check(!queue.Reader.Completion.IsCompleted);
        Check(queue.Reader.TryRead(out int abandoned) && abandoned == 1);
        Check(await Expect<IOException>(queue.Reader.Completion) == failure);
        Check(!queue.Reader.TryRead(out _));
    }

    static async Task CompetingClosers()
    {
        static async Task Produce(bool closeEarly)
        {
            var queue = Channel.CreateBounded<int>(2);
            var resume = Gate();

            async Task<bool> Slow()
            {
                await resume.Task;
                return queue.Writer.TryWrite(2);
            }
            async Task Fast()
            {
                await queue.Writer.WriteAsync(1);
                if (closeEarly) Check(queue.Writer.TryComplete());
            }

            Task<bool> slow = Slow();
            Task fast = Fast();
            await fast;
            resume.SetResult();
            await Task.WhenAll(fast, slow);
            Check(queue.Writer.TryComplete() == !closeEarly);
            Check(await slow == !closeEarly);
            var delivered = new List<int>();
            await foreach (int item in queue.Reader.ReadAllAsync()) delivered.Add(item);
            Check(closeEarly ? delivered.SequenceEqual([1]) : delivered.SequenceEqual([1, 2]));
        }

        await Produce(closeEarly: true);
        await Produce(closeEarly: false);
    }

    static async Task EarlyBreak()
    {
        var cleaning = Gate();
        var release = Gate();
        bool advanced = false, disposed = false;
        async IAsyncEnumerable<int> Rows()
        {
            try
            {
                yield return 1;
                advanced = true;
                yield return 2;
            }
            finally
            {
                cleaning.SetResult();
                await release.Task;
                disposed = true;
            }
        }

        async Task FirstOnly()
        {
            await foreach (int row in Rows())
            {
                Check(row == 1);
                break;
            }
        }

        Task reading = FirstOnly();
        await cleaning.Task;
        Check(!reading.IsCompleted && !advanced && !disposed);
        release.SetResult();
        await reading;
        Check(disposed && !advanced);
    }

    static async Task DisposalDependency()
    {
        static async Task Run(bool stopBeforeJoin)
        {
            var queue = Channel.CreateBounded<int>(1);
            using var abort = new CancellationTokenSource();
            var joining = Gate();
            var sinkError = new IOException();
            bool outerCatch = false;

            async IAsyncEnumerable<int> Rows()
            {
                // One buffered item and one pending producer. Nobody else reads.
                await queue.Writer.WriteAsync(1);
                Task producer = queue.Writer.WriteAsync(2, abort.Token).AsTask();
                try { yield return 0; }
                finally
                {
                    if (stopBeforeJoin) abort.Cancel();
                    joining.SetResult();
                    await Expect<OperationCanceledException>(producer);
                    Check(producer.IsCanceled);
                    queue.Writer.Complete();
                    Check(queue.Reader.TryRead(out int abandoned) && abandoned == 1);
                    await queue.Reader.Completion;
                }
            }

            async Task Consume()
            {
                try
                {
                    await foreach (int row in Rows())
                        throw sinkError;
                }
                catch (IOException error) when (error == sinkError)
                {
                    outerCatch = true;
                    abort.Cancel(); // Too late if disposal needs this to make progress.
                    throw;
                }
            }

            Task consuming = Consume();
            await joining.Task;
            if (!stopBeforeJoin)
            {
                Check(!outerCatch && !consuming.IsCompleted);
                abort.Cancel(); // Independent rescue, only for the broken path.
            }
            Check(await Expect<IOException>(consuming) == sinkError && outerCatch);
        }

        await Run(stopBeforeJoin: false);
        await Run(stopBeforeJoin: true);
    }

    sealed class DrainWorker : BackgroundService
    {
        readonly Channel<int> queue = Channel.CreateBounded<int>(2);
        public readonly TaskCompletionSource Active = Gate();
        public readonly TaskCompletionSource Resume = Gate();
        public readonly List<int> Completed = [];

        public bool Offer(int job) => queue.Writer.TryWrite(job);

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Contract here allows every accepted item to finish during orderly stop.
            await foreach (int job in queue.Reader.ReadAllAsync())
            {
                Active.TrySetResult();
                await Resume.Task;
                Completed.Add(job);
            }
        }

        public override async Task StopAsync(CancellationToken deadline)
        {
            queue.Writer.TryComplete();
            await base.StopAsync(deadline);
            if (ExecuteTask is { } work) await work.WaitAsync(deadline);
        }
    }

    static async Task ServiceDrain()
    {
        static async Task Stop(bool expire)
        {
            using var worker = new DrainWorker();
            using var deadline = new CancellationTokenSource();
            await worker.StartAsync(CancellationToken.None);
            Check(worker.Offer(1));
            await worker.Active.Task;
            Check(worker.Offer(2));
            Task stop = worker.StopAsync(deadline.Token);
            Check(!worker.Offer(3) && !stop.IsCompleted);
            if (expire)
            {
                deadline.Cancel();
                await Expect<OperationCanceledException>(stop);
                Check(!worker.ExecuteTask!.IsCompleted);
            }

            // The test owns the worker even if the deadline cut short its stop wait.
            worker.Resume.SetResult();
            if (!expire) await stop;
            await worker.ExecuteTask!;
            Check(worker.Completed.SequenceEqual([1, 2]));
        }

        await Stop(expire: false);
        await Stop(expire: true);
    }

    static async Task DroppedWrites()
    {
        var dropped = new List<int>();
        var queue = Channel.CreateBounded<int>(
            new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropWrite },
            dropped.Add);

        Check(queue.Writer.TryWrite(1));
        Check(queue.Writer.TryWrite(2));
        await queue.Writer.WriteAsync(3);
        queue.Writer.Complete();
        Check(await queue.Reader.ReadAsync() == 1);
        await queue.Reader.Completion;
        Check(dropped.SequenceEqual([2, 3]));
    }
}
