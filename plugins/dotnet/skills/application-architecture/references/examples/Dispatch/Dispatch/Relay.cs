namespace Dispatch;

// The provider must honor the same key and payload across retries.
public interface ICourier
{
    string Book(Request request);
}

public sealed class Relay(Ledger ledger, ICourier courier)
{
    public IReadOnlyList<Guid> Flush()
    {
        var uncertain = new List<Guid>();
        foreach (var request in ledger.Pending())
        {
            try
            {
                var receipt = courier.Book(request);
                ledger.Confirm(request.Id, receipt);
            }
            catch (TimeoutException)
            {
                uncertain.Add(request.Id);
            }
        }
        return uncertain;
    }
}
