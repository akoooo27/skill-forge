# Make a credit transfer atomic

Repair `Transfer.cs` in this .NET 11 / EF Core 10 SQLite fixture. The source debit currently persists even when the destination credit and journal insert fail. The caller opens and disposes one context per request and handles database write exceptions.

- A completed transfer debits the source and credits the destination by the same number of cents and creates one journal entry with the supplied account IDs and amount.
- Return `Rejected` with no persisted changes for a nonpositive amount, identical account IDs, a missing account, insufficient source funds or destination balance overflow.
- Keep all three changes atomic. A database write failure should reach the caller and leave the balances and journal unchanged. Preserve unrelated accounts and earlier journal entries.

Keep the existing public signature and model. A single save or multiple saves are both allowed. Run `dotnet run --project App.csproj` for the fixture, which uses its own in-memory SQLite connection.
