int passes = 0;
IEnumerable<Row> Feed()
{
    if (++passes != 1) throw new Exception("Reader reopened");
    yield return new("z", 5);
    yield return new("Y", 8);
    yield return new("Z", -5);
    yield return new("y", 2);
}
if (!Manifest.Summarize(Feed()).SequenceEqual(new Row[] { new("z", 0), new("Y", 10) })
    || Manifest.Summarize([]).Length != 0) throw new Exception("Totals");
try
{
    Manifest.Summarize([new("X", int.MaxValue), new("x", 1), new("X", -1)]);
    throw new Exception("Missed overflow");
}
catch (OverflowException) { }
Console.WriteLine("PROBE_OK");
