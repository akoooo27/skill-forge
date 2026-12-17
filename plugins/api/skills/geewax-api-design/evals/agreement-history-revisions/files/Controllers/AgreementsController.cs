using Agreements.Api.Contracts;
using Agreements.Api.Data;
using Microsoft.AspNetCore.Mvc;

namespace Agreements.Api.Controllers;

[ApiController]
[Route("v1/agreements")]
public sealed class AgreementsController(AgreementStore store) : ControllerBase
{
    [HttpGet]
    public ActionResult<ListAgreementsResponse> List([FromQuery] int? maxPageSize, [FromQuery] string? pageToken)
    {
        if (maxPageSize is < 0)
            return ValidationProblem("maxPageSize must not be negative.");
        var size = maxPageSize is null or 0 ? 25 : Math.Min(maxPageSize.Value, 200);
        // Page tokens are stubbed in this sample: the first page is always returned.
        var page = store.Agreements.Values.OrderBy(a => a.Id, StringComparer.Ordinal).Take(size).ToList();
        return new ListAgreementsResponse(page, NextPageToken: "");
    }

    [HttpGet("{agreementId}")]
    public ActionResult<Agreement> Get(string agreementId) =>
        store.Agreements.TryGetValue(agreementId, out var a) ? a : NotFound();

    [HttpPost]
    public ActionResult<Agreement> Create(CreateAgreementRequest request)
    {
        var now = DateTimeOffset.UtcNow;
        var a = new Agreement("agr_" + Guid.NewGuid().ToString("N")[..12], request.Title, request.CounterpartyName,
            request.Terms, "draft", now, now);
        store.Agreements[a.Id] = a;
        return CreatedAtAction(nameof(Get), new { agreementId = a.Id }, a);
    }

    [HttpPatch("{agreementId}")]
    public ActionResult<Agreement> Update(string agreementId, UpdateAgreementRequest request)
    {
        if (!store.Agreements.TryGetValue(agreementId, out var a))
            return NotFound();
        a = a with
        {
            Title = request.Title ?? a.Title,
            CounterpartyName = request.CounterpartyName ?? a.CounterpartyName,
            Terms = request.Terms ?? a.Terms,
            UpdateTime = DateTimeOffset.UtcNow,
        };
        store.Agreements[agreementId] = a;
        return a;
    }
}
