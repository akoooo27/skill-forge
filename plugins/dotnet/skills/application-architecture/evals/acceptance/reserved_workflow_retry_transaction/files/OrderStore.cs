using System;
using System.Threading.Tasks;

namespace Shop;

public interface IOrderStore
{
    Task<Order> Load(Guid id);
    Task MarkPaid(Guid id);
}

public sealed record Order(Guid Id, decimal Total, string Status);

// Implemented with a relational database. MarkPaid executes one UPDATE.
