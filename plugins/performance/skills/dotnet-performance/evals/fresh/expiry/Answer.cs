public sealed class TenantRules
{
    public List<string> Disabled { get; } = new();
    public bool Reject(string code) => Disabled.ToHashSet(StringComparer.OrdinalIgnoreCase).Contains(code);
}
