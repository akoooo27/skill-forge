A county grant system stores one award per nonprofit per round. An award's `approved_total_cents` is the cumulative amount authorized, and `disbursed_cents` is the cumulative amount actually paid. An amendment replaces the approved cumulative total, can lower it, and can never set it below cumulative disbursement. Money is already parsed into integer cents before this function runs. Both fields start at zero, never go negative, and only this function edits approval. `submit_amendment` receives a proposed cumulative total, such as 80_000 for an award approved for 100_000 with 60_000 paid. Assume sequential calls and that one entity save is atomic.

```python
def submit_amendment(award, proposed_total_cents):
    remaining = award.approved_total_cents - award.disbursed_cents
    if proposed_total_cents < remaining:
        raise InvalidAmendment()
    award.approved_total_cents += proposed_total_cents
```

Review the domain errors, provide a corrected version, and show the outcomes of independent proposals for 80_000, 50_000, and 60_000 against that initial award.
