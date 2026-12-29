using System.Threading;

public sealed class Decision
{
    readonly object gate = new();
    readonly CancellationTokenRegistration registration;
    string? outcome;

    public Decision(CancellationToken token)
    {
        registration = token.Register(() =>
        {
            lock (gate) outcome ??= "aborted";
        });
    }

    public string Finish()
    {
        lock (gate)
        {
            outcome ??= "sent";
            registration.Dispose();
            return outcome;
        }
    }
}
