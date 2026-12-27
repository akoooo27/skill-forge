# Reconcile a tracked account after a maintenance command

In EF Core 5.0 on SQL Server, a command handler stages an unrelated `AuditEntry` in the DbContext, then loads the affected `Account` and runs a parameterized SQL command in its existing transaction. That SQL marks the account dormant. The next rule must see the new database status and then write an audit description before the outer handler commits. Earlier code reads the account again, but the rule sees `Active`. A teammate suggests `ChangeTracker.Clear()` and another suggests making the entire DbContext no-tracking. Audit data and the existing transaction must be preserved.

Explain what is happening and give the minimal code change at the normal handler entry point. This account has no pending local edits, and the SQL command should affect exactly one existing account. Say how you would test that both the rule read and the audit persist correctly.
