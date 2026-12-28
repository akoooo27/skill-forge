var random = new Random(123);
string?[] keys = [null, "", "z", "i", "I", "Z", "ı", "İ", "A"];
for (int count = 0; count < 100; count++)
{
    var rates = Enumerable.Range(0, count).Select(i =>
        new Rate(keys[random.Next(keys.Length)], random.Next(-2, 3), i)).ToArray();
    string?[] orders = [..keys, "x", "i", null];
    var expected = orders.Select(k => rates.Where(r => StringComparer.OrdinalIgnoreCase.Equals(r.Code, k))
        .OrderByDescending(r => r.Priority).FirstOrDefault()?.Price);
    if (!Prices.Quote(orders, rates).SequenceEqual(expected)) throw new Exception($"Mismatch {count}");
}
Console.WriteLine("PROBE_OK");
