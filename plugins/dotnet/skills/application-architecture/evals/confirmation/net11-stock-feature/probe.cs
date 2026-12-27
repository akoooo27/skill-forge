#nullable enable
using Stock;

static void Need(bool ok, string message)
{
    if (!ok) throw new Exception(message);
}

static T Throws<T>(Action action) where T : Exception
{
    try { action(); } catch (T e) { return e; }
    throw new Exception($"Expected {typeof(T).Name}");
}

var ledger = new InMemoryStockLedger();
var service = new StockService(ledger);
var a = service.Receive("Widget", 10);
Need(a == new StockLevel("Widget", 10, 0), "receive creates level");
Need(ReferenceEquals(a, ledger.Find("Widget")), "saved level returned");
var b = service.Reserve("Widget", 4);
Need(b == new StockLevel("Widget", 10, 4), "reserve updates reserved");
Need(service.Receive("Widget", 3) == new StockLevel("Widget", 13, 4), "receive adds on hand");
Need(service.Reserve("Widget", 9) == new StockLevel("Widget", 13, 13), "reserve available balance");
Throws<InvalidOperationException>(() => service.Reserve("Widget", 1));
Need(ledger.Find("Widget") == new StockLevel("Widget", 13, 13), "insufficient left unchanged");
Throws<InvalidOperationException>(() => service.Reserve("Unknown", 1));
Need(ledger.Find("Unknown") is null, "missing left absent");
Throws<ArgumentException>(() => service.Receive("  ", 1));
Throws<ArgumentException>(() => service.Receive("Widget", 0));
Need(ledger.Find("Widget") == new StockLevel("Widget", 13, 13), "validation left unchanged");
service.Receive("widget", 2);
Need(ledger.Find("widget")?.OnHand == 2, "ordinal distinct SKU");
var maxLedger = new InMemoryStockLedger();
maxLedger.Save(new StockLevel("Max", int.MaxValue, 0));
var maxService = new StockService(maxLedger);
Throws<InvalidOperationException>(() => maxService.Receive("Max", 1));
Need(maxLedger.Find("Max") == new StockLevel("Max", int.MaxValue, 0), "overflow left unchanged");
var spy = new CountingLedger();
var subject = new StockService(spy);
var saved = subject.Receive(" ABC ", 5);
Need(spy.Writes == 1 && ReferenceEquals(saved, spy.Value) && saved.Sku == " ABC ", "single receive write");
var reserved = subject.Reserve(" ABC ", 5);
Need(spy.Writes == 2 && ReferenceEquals(reserved, spy.Value), "single reserve write");
Throws<InvalidOperationException>(() => subject.Reserve(" ABC ", 1));
Throws<ArgumentException>(() => subject.Reserve(" ABC ", -1));
Throws<ArgumentException>(() => subject.Reserve(null!, 1));
Need(spy.Writes == 2 && ReferenceEquals(reserved, spy.Value), "no failure writes");
Console.WriteLine("PROBE_OK");

sealed class CountingLedger : IStockLedger
{
    public int Writes { get; private set; }
    public StockLevel? Value { get; private set; }
    public StockLevel? Find(string sku) => Value?.Sku == sku ? Value : null;
    public void Save(StockLevel level) { Writes++; Value = level; }
}
