A film-production staffing service has this Python command. Refactor it using code or precise pseudocode. When an offer is still `offered`, a coordinator may withdraw it strictly before `respond_by`, and the currently assigned worker may decline it while it remains `offered`, before or after that deadline. Those are distinct outcomes. Anyone else is rejected. An already `accepted`, `withdrawn`, or `declined` offer rejects the command. Every successful action persists the resulting status and one audit entry containing actor, action, and time in the same transaction. Actors have one role each. The repository serializes commands per offer. The caller passes a trusted `now`. Errors may use any form. Include a few tests that demonstrate the refactor.

```python
def close_offer(offer, actor, now, db):
    if offer.status == 'offered' and (
        actor.is_coordinator or actor.id == offer.worker_id
    ):
        offer.status = 'withdrawn'
        db.save(offer)
        db.add_audit(offer.id, actor.id, 'closed', now)
    return offer.status
```

Answer in at most 360 words.
