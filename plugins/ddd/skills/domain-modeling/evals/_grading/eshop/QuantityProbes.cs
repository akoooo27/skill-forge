using System.Reflection;
using System.Text.Json;
using eShop.Ordering.Domain.AggregatesModel.OrderAggregate;
using eShop.Ordering.Domain.Exceptions;

var results = new SortedDictionary<string, string?>(StringComparer.Ordinal);
foreach (var (label, units) in new[] { ("zero", 0), ("negative", -1), ("int-min", int.MinValue) })
{
    Probe($"new-{label}", () => RejectNewProduct(units));
    Probe($"merge-{label}-lower-discount", () => RejectMerge(units, 1m));
    Probe($"merge-{label}-higher-discount", () => RejectMerge(units, 9m));
    Probe($"direct-{label}", () => RejectDirectAddition(units));
}

Probe("positive-merge", PositiveMerge);
Probe("positive-direct", PositiveDirectAddition);
Probe("merge-invalid-discount", RejectInvalidDiscount);

Console.WriteLine("QUANTITY_PROBES " + JsonSerializer.Serialize(new
{
    Checks = results,
    Api = PublicApi(),
}));
return results.Values.Any(result => result is not null) ? 1 : 0;

void Probe(string name, Action action)
{
    try
    {
        action();
        results.Add(name, null);
    }
    catch (ProbeFailure failure)
    {
        results.Add(name, failure.Message);
    }
}

static Order CreateOrder() => new(
    "user", "buyer", new Address("street", "city", "state", "country", "zip"),
    "payment-token", buyerId: 2, paymentMethodId: 3);

static Order SeededOrder()
{
    var order = CreateOrder();
    order.AddOrderItem(1, "mug", 10m, 2m, "original-picture", units: 2);
    order.AddOrderItem(2, "mug", 4m, 1m, "second-picture");
    return order;
}

static void RejectNewProduct(int units)
{
    var order = SeededOrder();
    RequireAtomicRejection(order, () =>
        order.AddOrderItem(3, "bowl", 10m, 0m, "bowl-picture", units));
}

static void RejectMerge(int units, decimal incomingDiscount)
{
    var order = SeededOrder();
    RequireAtomicRejection(order, () =>
        order.AddOrderItem(1, "renamed", 75m, incomingDiscount, "new-picture", units));
}

static void RejectDirectAddition(int units)
{
    var line = new OrderItem(1, "mug", 10m, 2m, "original-picture", units: 2);
    var before = LineValues(line);
    var events = line.DomainEvents?.ToArray();
    var error = Capture(() => line.AddUnits(units));
    VerifyRejection(error, before == LineValues(line) && SameEvents(events, line.DomainEvents));
}

static void RequireAtomicRejection(Order order, Action operation)
{
    var before = OrderValues(order);
    var lines = order.OrderItems.ToArray();
    var values = lines.Select(LineValues).ToArray();
    var lineEvents = lines.Select(line => line.DomainEvents?.ToArray()).ToArray();
    var events = order.DomainEvents?.ToArray();
    var error = Capture(operation);
    var current = order.OrderItems.ToArray();
    var unchanged = before == OrderValues(order)
        && ReferenceEquals(before.Address, order.Address)
        && ReferenceEquals(before.Buyer, order.Buyer)
        && SameEvents(events, order.DomainEvents)
        && lines.SequenceEqual(current, ReferenceEqualityComparer.Instance)
        && values.SequenceEqual(current.Select(LineValues))
        && current.Select((line, i) => SameEvents(lineEvents[i], line.DomainEvents)).All(same => same);
    VerifyRejection(error, unchanged);
}

static bool SameEvents(IEnumerable<object>? before, IEnumerable<object>? after) =>
    before is null ? after is null : after is not null
        && before.SequenceEqual(after, ReferenceEqualityComparer.Instance);

static OrderState OrderValues(Order order) => new(
    order.Id, order.OrderDate, order.Address, order.BuyerId, order.Buyer, order.PaymentId,
    order.OrderStatus, order.Description, order.GetTotal());

static LineState LineValues(OrderItem line) => new(
    line.Id, line.ProductId, line.ProductName, line.UnitPrice, line.Discount, line.PictureUrl, line.Units);

static Exception? Capture(Action operation)
{
    try
    {
        operation();
        return null;
    }
    catch (Exception error)
    {
        return error;
    }
}

static void VerifyRejection(Exception? error, bool unchanged)
{
    var failures = new List<string>();
    if (error is null)
        failures.Add("no exception");
    else if (error.GetType() != typeof(OrderingDomainException))
        failures.Add($"unexpected {error.GetType().FullName}");
    if (!unchanged)
        failures.Add("state changed");

    Ensure(failures.Count == 0, string.Join("; ", failures));
}

static void PositiveMerge()
{
    var order = SeededOrder();
    var original = order.OrderItems.Single(line => line.ProductId == 1);
    var other = order.OrderItems.Single(line => line.ProductId == 2);
    var otherValues = LineValues(other);

    Ensure(other.Units == 1 && order.GetTotal() == 24m, "default quantity or initial total changed");
    order.AddOrderItem(1, "renamed", 90m, 1m, "new-picture", units: 3);
    Ensure(original.Units == 5 && original.Discount == 2m && order.GetTotal() == 54m,
        "lower-discount merge changed quantity, discount, or total");

    order.AddOrderItem(1, "renamed again", 0.25m, 12m, "new-picture", units: 1);
    Ensure(order.OrderItems.Count == 2 && ReferenceEquals(order.OrderItems.Single(line => line.ProductId == 1), original),
        "merge replaced or duplicated the line");
    Ensure(ReferenceEquals(order.OrderItems.Single(line => line.ProductId == 2), other) && LineValues(other) == otherValues,
        "merge changed a different product");
    Ensure(LineValues(original) == new LineState(0, 1, "mug", 10m, 12m, "original-picture", 6),
        "higher-discount merge changed original item details or failed to apply the greater discount");
    Ensure(order.GetTotal() == 64m, "higher-discount merge changed total calculation");
}

static void PositiveDirectAddition()
{
    var line = new OrderItem(1, "mug", 10m, 2m, "original-picture");
    var before = LineValues(line);
    line.AddUnits(4);
    Ensure(before.Units == 1 && LineValues(line) == before with { Units = 5 },
        "positive direct addition changed other line values or used the wrong quantity");
}

static void RejectInvalidDiscount()
{
    var order = CreateOrder();
    order.AddOrderItem(1, "mug", 10m, -2m, "original-picture", units: 2);
    RequireAtomicRejection(order, () =>
        order.AddOrderItem(1, "mug", 10m, -1m, "original-picture", units: 1));
}

static string[] PublicApi()
{
    const BindingFlags members = BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.NonPublic
        | BindingFlags.Static | BindingFlags.Instance;
    var api = typeof(Order).Assembly.GetExportedTypes().Select(type => $"exported {type.FullName}").ToList();
    foreach (var type in new[] { typeof(Order), typeof(OrderItem) })
    {
        var interfaces = string.Join(",", type.GetInterfaces().Select(i => i.FullName).Order(StringComparer.Ordinal));
        api.Add($"{type.FullName}: {type.Attributes} {type.BaseType} {interfaces}");
        foreach (var member in type.GetMembers(members))
        {
            string? signature = member switch
            {
                MethodBase method when method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly =>
                    DescribeMethod(method),
                PropertyInfo property when property.GetAccessors(nonPublic: true)
                    .Any(accessor => accessor.IsPublic || accessor.IsFamily || accessor.IsFamilyOrAssembly) =>
                    $"{property} {property.Attributes}",
                FieldInfo field when field.IsPublic || field.IsFamily || field.IsFamilyOrAssembly =>
                    $"{field} {field.Attributes} {(field.IsLiteral ? field.GetRawConstantValue() : null)}",
                EventInfo @event when @event.AddMethod is { } add
                    && (add.IsPublic || add.IsFamily || add.IsFamilyOrAssembly) =>
                    $"{@event} {@event.Attributes}",
                Type nested when nested.IsNestedPublic || nested.IsNestedFamily || nested.IsNestedFamORAssem =>
                    $"{nested} {nested.Attributes}",
                _ => null,
            };
            if (signature is not null)
            {
                var attributes = string.Join(" ", member.CustomAttributes.Select(item => item.ToString())
                    .Order(StringComparer.Ordinal));
                api.Add($"{type.FullName} {member.MemberType} {signature} {attributes}".TrimEnd());
            }
        }
    }

    return api.Order(StringComparer.Ordinal).ToArray();
}

static string DescribeMethod(MethodBase method)
{
    var parameters = method.GetParameters().Select(parameter =>
    {
        var defaultValue = parameter.HasDefaultValue
            ? JsonSerializer.Serialize(parameter.RawDefaultValue)
            : string.Empty;
        return $"{parameter.ParameterType} {parameter.Name} {parameter.Attributes} {defaultValue}";
    });
    return $"{method} {method.Attributes} [{string.Join(", ", parameters)}]";
}

static void Ensure(bool condition, string message)
{
    if (!condition)
        throw new ProbeFailure(message);
}

sealed record OrderState(
    int Id, DateTime Date, Address Address, int? BuyerId, object? Buyer, int? PaymentId,
    OrderStatus Status, string? Description, decimal Total);

sealed record LineState(
    int Id, int ProductId, string Name, decimal Price, decimal Discount, string Picture, int Units);

sealed class ProbeFailure(string message) : Exception(message);
