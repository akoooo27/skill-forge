using Ledger.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Ledger.Api.Controllers;

[ApiController]
[Route("v1/accounts")]
public sealed class AccountsController : ControllerBase
{
    [HttpGet("{accountId}")]
    public ActionResult<Account> Get(string accountId) =>
        accountId.StartsWith("acc_", StringComparison.Ordinal)
            ? new Account(accountId, "Main account", "EUR", DateTimeOffset.UnixEpoch)
            : NotFound();
}
