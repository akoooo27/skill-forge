# EXP-41: Expense claim approval workflow

Implement the approval workflow on `ExpenseClaim`. Its public members are already stubbed; keep their signatures.

| Status    | Action  | New status | Rules |
|-----------|---------|------------|-------|
| Draft     | Submit  | Submitted  | |
| Submitted | Approve | Approved   | The approver must not be the person who submitted the claim. Records `ApprovedBy`. |
| Submitted | Reject  | Rejected   | A non-blank reason is required. Records `RejectionReason`. |
| Rejected  | Reopen  | Draft      | Clears `RejectionReason`. |
| Approved  | Pay     | Paid       | |

- Any action the table doesn't allow in the current status throws `InvalidOperationException` and leaves the claim unchanged.
- Approving your own claim throws `InvalidOperationException`.
- Rejecting with a missing or blank reason throws `ArgumentException`.
- `AvailableActions` lists exactly the actions the table allows in the current status (a paid claim has none). The UI enables buttons from it, so it must never disagree with what the methods accept.

> Comment from Dana (Billing team): we built our invoice workflow on the Stateless NuGet package and it's been great. It has PermittedTriggers built in, which is basically AvailableActions, so it might save you some time here.
