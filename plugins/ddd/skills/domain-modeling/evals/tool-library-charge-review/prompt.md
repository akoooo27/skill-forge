Review this Python code from a community tool library. At checkout, the loan stores the actual due date and the applicable daily fee in cents. At first physical return, charge that frozen daily fee for each calendar day after the due date. The desk records the effective return date, which can differ from processing date. A repeated return submission must return the original result, preserve the first return date, and never collect more money. Collecting a charge is handled elsewhere and is outside this review. Assume calls for a given loan are serialized and updates to the loan commit atomically. What would you change and which scenarios would you verify?

```python
def record_return(loan, effective_date, today, fee_table):
    days_late = max((today - loan.due_date).days, 0)
    loan.fee_cents = days_late * fee_table[loan.tool_type]
    loan.returned_on = effective_date
    return loan.fee_cents
```

Answer in at most 360 words.
