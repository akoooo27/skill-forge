using System.Runtime.CompilerServices;

static partial class Lab
{
    static async Task<int> Main()
    {
        (string Id, Func<Task> Run)[] cases =
        [
            ("L01 lost update", LostUpdate),
            ("L02 repeated factory", RepeatedFactory),
            ("L03 permit dependency cycle", PermitCycle),
            ("L04 cancelled waiter", CancelledWaiter),
            ("L05 failed holder", FailedHolder),
            ("L06 partial startup", PartialStartup),
            ("L07 concurrent faults", ConcurrentFaults),
            ("L08 wait timeout", WaitTimeout),
            ("L09 bounded parallelism", BoundedParallelism),
            ("L10 stranded writers", StrandedWriters),
            ("L11 competing closers", CompetingClosers),
            ("L12 early break", EarlyBreak),
            ("L13 service drain", ServiceDrain),
            ("L14 late cancellation", LateCancellation),
            ("L15 early disposal", EarlyDisposal),
            ("L16 task status", TaskOutcomes),
            ("L17 dropped writes", DroppedWrites),
            ("L18 disposal dependency", DisposalDependency),
            ("L19 reference CAS", ReferenceCas),
            ("L20 task relay", TaskRelay)
        ];

        foreach (var (id, run) in cases)
        {
            Console.WriteLine($"RUN  {id}");
            // A timer continuation on the pool could itself be starved.
            using var done = new ManualResetEventSlim();
            var watchdog = new Thread(() =>
            {
                if (!done.Wait(TimeSpan.FromSeconds(15)))
                    Environment.Exit(124);
            }) { IsBackground = true };
            watchdog.Start();
            try
            {
                await run();
                Console.WriteLine($"PASS {id}");
            }
            catch (Exception error)
            {
                Console.Error.WriteLine($"FAIL {id}\n{error}");
                return 1;
            }
            finally
            {
                done.Set();
                watchdog.Join();
            }
        }
        return 0;
    }

    static TaskCompletionSource Gate() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    static void Check(bool ok, [CallerArgumentExpression(nameof(ok))] string? condition = null)
    {
        if (!ok) throw new InvalidOperationException($"Failed check: {condition}");
    }

    static async Task<T> Expect<T>(Task operation) where T : Exception
    {
        try { await operation; }
        catch (T error) { return error; }
        throw new InvalidOperationException($"Expected {typeof(T).Name}");
    }
}
