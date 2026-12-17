using Microsoft.AspNetCore.DataProtection;

namespace Projects.Api.Data;

// Page tokens are encrypted and expire after one hour, so clients can't read or build them.
public sealed class PageTokens(IDataProtectionProvider provider)
{
    private readonly ITimeLimitedDataProtector _protector =
        provider.CreateProtector("Projects.PageTokens").ToTimeLimitedDataProtector();

    public string Protect(string lastId) => _protector.Protect(lastId, TimeSpan.FromHours(1));

    public bool TryUnprotect(string token, out string? lastId)
    {
        try { lastId = _protector.Unprotect(token); return true; }
        catch (System.Security.Cryptography.CryptographicException) { lastId = null; return false; }
    }
}
