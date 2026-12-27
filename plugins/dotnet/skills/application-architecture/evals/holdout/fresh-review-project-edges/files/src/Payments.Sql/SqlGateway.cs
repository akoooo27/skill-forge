using Core;
namespace Payments.Sql;
public sealed class SqlGateway(IClock clock)
{
    public DateTimeOffset Created { get; } = clock.UtcNow;
}
