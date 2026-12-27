public sealed record CheckoutRequest(string Sku, int Quantity);
public interface IOrders { Task<Guid> Place(CheckoutRequest req); }
public interface IInventory { Task Reserve(string sku, int quantity); }
public sealed class RentalDb(DbContextOptions<RentalDb> options) : DbContext(options)
{ public DbSet<Order> Orders => Set<Order>(); public DbSet<Stock> Stock => Set<Stock>(); }
public sealed class Order(Guid id, string sku, int quantity, string status)
{ public Guid Id { get; } = id; public string Sku { get; } = sku; public int Quantity { get; } = quantity; public string Status { get; set; } = status; }
public sealed class Stock { public string Sku { get; set; } = ""; public int Available { get; set; } }
