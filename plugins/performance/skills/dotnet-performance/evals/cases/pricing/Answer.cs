public record Rate(string? Code, int Priority, decimal Price);
public static class Prices
{
    public static decimal?[] Quote(string?[] orders, Rate[] rates) =>
        orders.Select(code => rates.Where(r => StringComparer.OrdinalIgnoreCase.Equals(r.Code, code))
            .OrderByDescending(r => r.Priority).FirstOrDefault()?.Price).ToArray();
}
