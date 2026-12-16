# Example 2: State and Strategy in one class (media player)

**Request.** "Our `Player` class has `switch (status)` in `Play`, `Pause`, `Stop` and `Next`, and the rules keep drifting apart. Also users want 'shuffle' and 'in order' playback. Refactor."

**Gate.** Present force: the same status `switch` is repeated in four methods, and bugs come from them disagreeing. Shuffle vs in-order is a second real variant. **Passes**, for two separate forces.

**Symptoms (decision-guide §2).** "`switch` on a status enum in many methods" → State. "Algorithm chosen by the user" → Strategy.

**Neighbours (neighbours.md §1).** Who changes the behaviour? The player moves between Stopped/Playing/Paused **by itself** in response to triggers → State. The user picks the order and it stays until they change it → Strategy.

**Lightest forms (decision-guide §4).**
- State: the classic class-per-state form is "terrible" (ch23, p. 386); a switch expression over (state, trigger) keeps every transition in one place (ch23 Encoding Transitions with Switch Expressions, pp. 392–394).
- Strategy: one operation (pick the next index), so a delegate is enough (ch24 Functional Strategy, p. 408).

```csharp
public enum PlayerState { Stopped, Playing, Paused }

public enum PlayerTrigger { Play, Pause, Stop }

public static class PlayerRules
{
    // Every allowed transition in one place; null means "not allowed".
    public static PlayerState? Next(PlayerState state, PlayerTrigger trigger) => (state, trigger) switch
    {
        (PlayerState.Stopped, PlayerTrigger.Play) => PlayerState.Playing,
        (PlayerState.Playing, PlayerTrigger.Pause) => PlayerState.Paused,
        (PlayerState.Paused, PlayerTrigger.Play) => PlayerState.Playing,
        (PlayerState.Playing or PlayerState.Paused, PlayerTrigger.Stop) => PlayerState.Stopped,
        _ => null,
    };
}

public sealed class Player
{
    private readonly IReadOnlyList<string> _tracks;
    private int _current;

    public Player(IReadOnlyList<string> tracks, Func<int, int, int> nextIndex)
    {
        _tracks = tracks;
        NextIndex = nextIndex;
    }

    public PlayerState State { get; private set; } = PlayerState.Stopped;

    // Strategy: (current index, track count) -> next index. Replaceable at runtime.
    public Func<int, int, int> NextIndex { get; set; }

    public string CurrentTrack => _tracks[_current];

    public bool Fire(PlayerTrigger trigger)
    {
        PlayerState? next = PlayerRules.Next(State, trigger);
        if (next is null)
        {
            return false;
        }

        State = next.Value;
        return true;
    }

    public void Skip() => _current = NextIndex(_current, _tracks.Count);
}

public static class PlaybackOrders
{
    public static int InOrder(int current, int count) => (current + 1) % count;

    public static Func<int, int, int> Shuffle(Random random) => (_, count) => random.Next(count);
}
```

**Report excerpt.** "State (ch23) for status, as an enum plus one switch expression (pp. 392–394), not state classes (p. 386). Strategy (ch24) for playback order, as a delegate because it is a single operation (p. 408). The two answer different questions: the player changes its own status; the user chooses the order."
