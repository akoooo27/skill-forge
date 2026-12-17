using Ledger.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Ledger.Api.Controllers;

[ApiController]
[Route("v1/accounts/{accountId}/transactions")]
public sealed class TransactionsController : ControllerBase
{
    // maxPageSize is a maximum (default 50, capped at 500); an empty nextPageToken means the end.
    [HttpGet]
    public ActionResult<ListTransactionsResponse> List(
        string accountId,
        [FromQuery] int? maxPageSize,
        [FromQuery] string? pageToken,
        [FromQuery] DateTimeOffset? bookedFrom,
        [FromQuery] DateTimeOffset? bookedTo)
    {
        if (maxPageSize is < 0)
            return ValidationProblem("maxPageSize must not be negative.");
        return new ListTransactionsResponse([], NextPageToken: "");
    }
}
