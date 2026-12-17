using Microsoft.AspNetCore.Mvc;
using Orders.Api.Contracts;
using Orders.Api.Services;

namespace Orders.Api.Controllers;

[ApiController]
[Route("v1/orders")]
public sealed class OrdersController(OrderStore store, IPaymentGateway payments, IEmailSender email) : ControllerBase
{
    [HttpGet]
    public ActionResult<List<OrderDto>> List() =>
        store.Orders.Values.OrderByDescending(o => o.CreatedAt).ToList();

    [HttpGet("{orderId}")]
    public ActionResult<OrderDto> Get(string orderId) =>
        store.Orders.TryGetValue(orderId, out var order) ? order : NotFound();

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderRequest request, CancellationToken ct)
    {
        var total = request.Lines.Sum(l => l.Quantity * l.UnitPrice);
        await payments.ChargeAsync(request.PaymentToken, total, ct);

        var order = new OrderDto(
            "ord_" + Guid.NewGuid().ToString("N")[..12],
            request.CustomerEmail,
            request.Lines,
            request.ShippingAddress,
            request.Notes,
            request.GiftMessage,
            "placed",
            DateTimeOffset.UtcNow);
        store.Orders[order.Id] = order;

        await email.SendOrderConfirmationAsync(request.CustomerEmail, order.Id, ct);
        return CreatedAtAction(nameof(Get), new { orderId = order.Id }, order);
    }

    [HttpPut("{orderId}")]
    public ActionResult<OrderDto> Update(string orderId, UpdateOrderRequest request)
    {
        if (!store.Orders.TryGetValue(orderId, out var order))
            return NotFound();

        order = order with
        {
            ShippingAddress = request.ShippingAddress,
            Notes = request.Notes,
            GiftMessage = request.GiftMessage,
        };
        store.Orders[orderId] = order;
        return order;
    }

    [HttpDelete("{orderId}")]
    public IActionResult Delete(string orderId) =>
        store.Orders.TryRemove(orderId, out _) ? NoContent() : NotFound();

    [HttpPost("{orderId}:cancel")]
    public ActionResult<OrderDto> Cancel(string orderId)
    {
        if (!store.Orders.TryGetValue(orderId, out var order))
            return NotFound();
        if (order.Status == "shipped")
            return Conflict();

        order = order with { Status = "cancelled" };
        store.Orders[orderId] = order;
        return order;
    }
}
