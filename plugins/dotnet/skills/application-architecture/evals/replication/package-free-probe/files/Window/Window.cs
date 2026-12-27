namespace Window;

public static class Availability
{
    public static int? FindAvailable(int start, int count, IEnumerable<int>? blocked)
    {
        if (count <= 0) return start;
        var occupied = blocked?.ToHashSet() ?? new HashSet<int>();
        for (var candidate = Math.Max(0, start); candidate <= 1000; candidate++)
        {
            var free = true;
            for (var offset = 0; offset < count; offset++)
                if (occupied.Contains(candidate + offset)) { free = false; break; }
            if (free) return candidate;
        }
        return null;
    }
}

public static class InteractiveReservations
{
    public static int? Find(int start, int count, IEnumerable<int>? blocked) => Availability.FindAvailable(start, count, blocked);
}

public static class ImportReservations
{
    public static int? Find(int start, int count, IEnumerable<int>? blocked) => count > 0 ? start : null;
}
