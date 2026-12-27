A festival volunteer roster imported from prior years stores assignments as start and end instants. The same volunteer can work consecutive segments, but cannot overlap two committed assignments. Assignments use half-open intervals. A proposed assignment can overlap any assignment and is excluded from the published roster. A scheduler confirms proposals through the only write path for new committed assignments, and calls to that path are serialized per volunteer. Existing committed assignments are valid and must retain their timestamps and IDs. Here is the current Python code.

```python
def confirm(proposal, assignments):
    if any(a.end >= proposal.start and a.start <= proposal.end
           for a in assignments):
        raise Conflict()
    proposal.status = 'confirmed'
    return proposal
```

The caller supplies every assignment for that volunteer, including the proposal being confirmed. The caller saves the returned assignment on success. In at most 360 words, show a minimal replacement and explain what to test. Confirming an already confirmed record should return it unchanged, and a segment with an end at or before its start cannot be newly confirmed.
