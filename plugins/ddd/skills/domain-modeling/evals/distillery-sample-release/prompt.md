A distillery quarantines new production batches. A batch can be released only after a lab analyst records a passing lab result and a different person acting as cellar lead signs off. A failed result ends that sample's review. A new attempt needs a new sample record and neither decision carries over. Existing records keep batch sample IDs, actor IDs, result, and sign-off, but this proposed helper ignores them:

```python
def update(batch, action, actor):
    if action in ('pass', 'sign'):
        batch.ready = True
    if action == 'fail':
        batch.ready = False
    return batch.ready
```

Replace this helper with a domain-facing design. Name the inputs and transitions, sketch the release check, and explain how a retry sample changes which facts are eligible. The quarantine status must still be available to existing read callers.
