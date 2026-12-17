using Customers.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Customers.Api.Controllers;

[ApiController]
[Route("v1/customers")]
public sealed class CustomersController : ControllerBase
{
    private static readonly List<CustomerDto> Customers =
    [
        new("cus_7k2m9q", "Ada Lovelace", "ada@example.com", CustomerTier.Pro, DateTimeOffset.Parse("2024-02-01T10:00:00Z")),
        new("cus_p4x8w1", "Grace Hopper", "grace@example.com", CustomerTier.Enterprise, DateTimeOffset.Parse("2024-03-15T08:30:00Z")),
    ];

    [HttpGet]
    public ActionResult<CustomerPage> List(int? maxPageSize, string? pageToken) =>
        new CustomerPage(Customers.Take(Math.Clamp(maxPageSize ?? 50, 1, 500)).ToList(), null);

    [HttpGet("{customerId}")]
    public ActionResult<CustomerDto> Get(string customerId) =>
        Customers.FirstOrDefault(c => c.Id == customerId) is { } c ? c : Problem("Customer not found.", statusCode: 404);
}
