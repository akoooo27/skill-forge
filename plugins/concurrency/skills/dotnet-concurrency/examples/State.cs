using System.Collections.Concurrent;

static partial class Lab
{
    static async Task LostUpdate()
    {
        static async Task<int> Count(bool atomic)
        {
            int count = 0;
            var resume = Gate();
            async Task Add()
            {
                int before = Volatile.Read(ref count);
                await resume.Task;
                if (atomic) Interlocked.Increment(ref count);
                else Volatile.Write(ref count, before + 1);
            }

            // Both prefixes have sampled zero before either writer may resume.
            Task pair = Task.WhenAll(Add(), Add());
            resume.SetResult();
            await pair;
            return count;
        }

        Check(await Count(atomic: false) == 1);
        Check(await Count(atomic: true) == 2);
    }

    static async Task RepeatedFactory()
    {
        static async Task<int> Notifications(bool defer)
        {
            int sent = 0;
            var cache = new ConcurrentDictionary<string, Lazy<int>>();
            using var both = new Barrier(2);

            Lazy<int> Factory(string key)
            {
                var candidate = new Lazy<int>(() => Interlocked.Increment(ref sent));
                if (!defer) _ = candidate.Value; // Broken. Both candidates notify.
                if (!both.SignalAndWait(TimeSpan.FromSeconds(5))) throw new TimeoutException();
                return candidate;
            }

            // Blocking rendezvous only for this experiment. Give both callers a thread.
            Task<int> Call() => Task.Factory.StartNew(
                () => cache.GetOrAdd("invoice", Factory).Value,
                CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);

            int[] results = await Task.WhenAll(Call(), Call());
            Check(cache.Count == 1 && results[0] == results[1]);
            return sent;
        }

        Check(await Notifications(defer: false) == 2);
        Check(await Notifications(defer: true) == 1);
    }

    static async Task PermitCycle()
    {
        using var permit = new SemaphoreSlim(1, 1);
        using var rescue = new CancellationTokenSource();
        int visits = 0;

        async Task Child(CancellationToken token)
        {
            await permit.WaitAsync(token);
            try { visits++; }
            finally { permit.Release(); }
        }

        async Task Parent(bool nest, CancellationToken token)
        {
            await permit.WaitAsync();
            try
            {
                if (nest) await Child(token); // Only this parent's finally can let the child in.
            }
            finally { permit.Release(); }
            if (!nest) await Child(token);
        }

        Task stuck = Parent(nest: true, rescue.Token);
        Check(!stuck.IsCompleted && permit.CurrentCount == 0);
        rescue.Cancel();
        await Expect<OperationCanceledException>(stuck);
        Check(visits == 0 && permit.CurrentCount == 1);

        await Parent(nest: false, CancellationToken.None);
        Check(visits == 1 && permit.CurrentCount == 1);
    }

    static async Task WithPermit(SemaphoreSlim gate, CancellationToken token, Func<Task> body)
    {
        await gate.WaitAsync(token);
        try { await body(); }
        finally { gate.Release(); }
    }

    static async Task CancelledWaiter()
    {
        using var gate = new SemaphoreSlim(1, 1);
        using var stop = new CancellationTokenSource();
        bool entered = false;
        await gate.WaitAsync();
        try
        {
            Task waiter = WithPermit(gate, stop.Token, () =>
            {
                entered = true;
                return Task.CompletedTask;
            });
            Check(!waiter.IsCompleted);
            stop.Cancel();
            await Expect<OperationCanceledException>(waiter);
            Check(waiter.IsCanceled && !entered && gate.CurrentCount == 0);
        }
        finally { gate.Release(); }
        Check(gate.CurrentCount == 1);
    }

    static async Task FailedHolder()
    {
        using var gate = new SemaphoreSlim(1, 1);
        var body = Gate();
        Task holder = WithPermit(gate, CancellationToken.None, () => body.Task);
        bool entered = false;
        Task next = WithPermit(gate, CancellationToken.None, () =>
        {
            entered = true;
            return Task.CompletedTask;
        });
        Check(!next.IsCompleted);
        var fault = new IOException();
        body.SetException(fault);
        Check(await Expect<IOException>(holder) == fault);
        await next;
        Check(entered && gate.CurrentCount == 1);
    }

    sealed record Stock(int Free);

    static Task ReferenceCas()
    {
        // A tries to reserve. B republishes an equal but distinct snapshot.
        // Each reads once and attempts one conditional write. No retries.
        static bool Matches(string order, bool byIdentity)
        {
            Stock current = new(1);
            Stock? a = null, b = null;
            bool claimed = false;
            foreach (char step in order)
            {
                switch (step)
                {
                    case 'a': a = Volatile.Read(ref current); break;
                    case 'b': b = Volatile.Read(ref current); break;
                    case 'A':
                        Stock seen = Interlocked.CompareExchange(ref current, new Stock(0), a!);
                        claimed = byIdentity ? ReferenceEquals(seen, a) : seen == a;
                        break;
                    case 'B':
                        Interlocked.CompareExchange(ref current, b! with { }, b);
                        break;
                }
            }
            return claimed == (current.Free == 0);
        }

        // All shuffles of aA and bB that preserve each caller's program order.
        string[] orders = ["aAbB", "abAB", "abBA", "baAB", "baBA", "bBaA"];
        Check(orders.Where(s => !Matches(s, false)).SequenceEqual(["abBA", "baBA"]));
        foreach (string order in orders) Check(Matches(order, true));
        return Task.CompletedTask;
    }
}
