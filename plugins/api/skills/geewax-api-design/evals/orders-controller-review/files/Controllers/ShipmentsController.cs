using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Orders.Api.Contracts;
using Orders.Api.Services;

namespace Orders.Api.Controllers;

[ApiController]
[Route("v1/shipments")]
public sealed class ShipmentsController(OrderStore store, IDataProtectionProvider protection) : ControllerBase
{
    // Documented: default page size 25, at most 200 per page; page tokens are opaque and expire after 1 hour.
    private const int DefaultPageSize = 25;
    private const int MaxPageSize = 200;

    private ITimeLimitedDataProtector Tokens =>
        protection.CreateProtector("shipments-page-token").ToTimeLimitedDataProtector();

    [HttpGet]
    public ActionResult<ListShipmentsResponse> List([FromQuery] int? maxPageSize, [FromQuery] string? pageToken)
    {
        if (maxPageSize is < 0)
            return ValidationProblem("maxPageSize must not be negative.");

        string? after = null;
        if (!string.IsNullOrEmpty(pageToken))
        {
            try { after = Tokens.Unprotect(pageToken); }
            catch (CryptographicException) { return ValidationProblem("pageToken is invalid or expired."); }
        }

        var size = maxPageSize is null or 0 ? DefaultPageSize : Math.Min(maxPageSize.Value, MaxPageSize);
        var ordered = store.Shipments.Values.OrderBy(s => s.Id, StringComparer.Ordinal);
        var page = (after is null ? ordered : ordered.Where(s => string.CompareOrdinal(s.Id, after) > 0))
            .Take(size + 1)
            .ToList();

        var next = page.Count > size ? Tokens.Protect(page[size - 1].Id, TimeSpan.FromHours(1)) : "";
        return new ListShipmentsResponse(page.Take(size).ToList(), next);
    }
}
