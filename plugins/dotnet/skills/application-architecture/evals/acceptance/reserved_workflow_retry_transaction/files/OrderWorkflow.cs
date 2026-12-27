using System;
using System.Threading.Tasks;

namespace Shop;

public sealed class OrderWorkflow(IOrderStore store, IPayments payments)
{
    public async Task Confirm(Guid orderId)
    {
        var order = await store.Load(orderId);
        if (order.Status == "Paid") return;

        await payments.Charge(order.Id, order.Total);
        await store.MarkPaid(order.Id);
    }
}

public interface IPayments
{
    Task Charge(Guid orderId, decimal amount);
}
