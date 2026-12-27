using Core;
using Payments.Sql;

namespace Checkout;

public static class Composition
{
    public static SqlGateway Register(IClock clock) => new(clock);
}
