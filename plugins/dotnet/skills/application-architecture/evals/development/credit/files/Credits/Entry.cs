namespace Credits;
public sealed class Counter(Account account)
{
    public bool Apply(string id, int units) => units > 0 && account.Add(units);
}
public sealed class Import(Account account)
{
    public bool Apply(string id, int units) => account.Add(units);
}
