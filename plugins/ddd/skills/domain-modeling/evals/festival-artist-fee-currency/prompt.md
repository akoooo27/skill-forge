Review this proposed settlement logic for a film festival. Each signed screening contract gives the artist a gross fee and currency. Approved deductions must be in that same currency. The remainder goes to the artist. Finance also asks for the sum of remainders per currency for each settlement run. Deduction totals above the fee are invalid, and zero is valid. Inputs are exact integer minor units. Existing reads use the signed contract's original values. Code:

```python
def settle(contract, deductions, totals):
    fee = contract.fee_minor
    for deduction in deductions:
        fee -= deduction.minor
    contract.fee_minor = max(0, fee)
    totals['USD'] += contract.fee_minor
    return contract.fee_minor
```

Identify the unsafe domain behaviors and sketch a corrected settlement result and run summary. An invalid item should leave the contract and the summary untouched.
