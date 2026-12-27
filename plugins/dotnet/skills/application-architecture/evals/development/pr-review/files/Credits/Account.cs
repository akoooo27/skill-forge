namespace Credits;
public sealed class Account
{
    private readonly Balance _balance = new() { Units = 10 };
    public Balance Snapshot() => _balance;
    public bool Debit(int units)
    {
        if (units <= 0 || units > _balance.Units) return false;
        _balance.Units -= units;
        return true;
    }
}

public sealed class Balance { public int Units { get; set; } }
