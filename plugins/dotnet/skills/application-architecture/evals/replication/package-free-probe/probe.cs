using Window;

static void Need(bool ok, string label) { if (!ok) throw new Exception(label); }
int?[] expected = { 8, 8 };
Need(InteractiveReservations.Find(4, 3, new[] { 4, 5, 7, 5 }) == expected[0], "interactive earliest contiguous");
Need(ImportReservations.Find(4, 3, new[] { 4, 5, 7, 5 }) == expected[1], "import shared behavior");
Need(Availability.FindAvailable(1000, 2, Array.Empty<int>()) is null, "domain end");
Need(Availability.FindAvailable(-3, 1, new[] { -10 }) == 0, "lower bound");
Need(Availability.FindAvailable(3, 0, null) is null, "nonpositive");
Need(Availability.FindAvailable(0, 2, new[] { 1001 }) == 0, "outside domain");
Need(ImportReservations.Find(999, 2, null) == 999, "last legal window");
Need(Availability.FindAvailable(0, 1001, null) == 0, "whole domain");
Need(InteractiveReservations.Find(0, int.MaxValue, null) is null, "count overflow");
Need(ImportReservations.Find(int.MaxValue, 1, null) is null, "start overflow");
Need(ImportReservations.Find(0, 1, new[] { 0 }) == 1, "import respects blocks");
Console.WriteLine("PROBE_OK");
