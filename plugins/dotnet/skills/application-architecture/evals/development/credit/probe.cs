using Credits;
static void Check(bool ok) { if (!ok) throw new Exception("credit invariant"); }
var a = new Account();
var c = new Counter(a);
var i = new Import(a);
Check(!i.Apply(" ", 1) && !c.Apply("X", 0) && !i.Apply("X", -2));
Check(!i.Apply("X", 11) && c.Apply("X", 7) && !i.Apply("X", int.MaxValue));
Check(!c.Apply("X", 3) && i.Apply("x", 3) && i.Apply("X", 7) && a.Used == 10);
var b = new Account();
var wins = Enumerable.Range(0, 100).AsParallel().Count(n => new Import(b).Apply(n.ToString(), 6));
Check(wins == 1 && b.Used == 6);
Check(new Import(new Account()).Apply("X", 10));
Console.WriteLine("PROBE_OK");
