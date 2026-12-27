A housing cooperative calculates voting eligibility separately for each meeting. A member may vote if their membership was active when that meeting's roll closed, as long as the member was not suspended at that instant. A subsequent change never alters an already closed roll. This repository keeps membership and suspension periods, with inclusive starts and exclusive ends, keyed by member ID. It stores each closed meeting's roll-close instant. No periods may be edited retroactively. This code is called only for closed meetings:

```python
def can_vote(member, meeting):
    return member.active and not member.suspended
```

All callers currently get the member's current flags. Propose a refactor with short pseudocode, say where the decision and historical lookup belong, and show why a member who joins at the close and one whose suspension starts at the close are treated differently. Use the existing historical data.
