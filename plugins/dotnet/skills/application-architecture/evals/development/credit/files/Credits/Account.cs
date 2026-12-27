namespace Credits;
public sealed class Account
{
    public int Used { get; private set; }
    internal bool Add(int units)
    {
        Used += units;
        return true;
    }
}
