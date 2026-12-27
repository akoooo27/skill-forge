using Credits;
using Orders;
public sealed class Checkout(Account account)
{
    public int Display() => account.Snapshot().Units;
    public bool Confirm(Quote quote)
    {
        return account.Debit(quote.Units);
    }
}
