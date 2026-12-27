# Preserve invoice numbers through a pending SQLite migration

A billing service now calls an invoice's external reference `InvoiceNumber`. The last shipped schema stores those references in the required `ExternalNumber` column of `Invoices`. The pending migration was scaffolded as a remove-and-add pair and has yet to be deployed. Repair only `RenameInvoiceNumber.cs` in this .NET 11 / EF Core 10 SQLite fixture. Keep the migration identity and the current application's model.

- Applying the pending migration must preserve every existing invoice and its exact reference. After upgrade the required column must be named `InvoiceNumber`, with `IX_Invoices_Lookup` still indexing `CustomerId` followed by that reference.
- Downgrading to the initial migration must restore the original column name and index and preserve edits and invoices written while the upgraded schema was active.
- Running EF's latest migration again on a current database must leave the data intact. Applying the fixed migration again after a downgrade must work too.

Run `dotnet run --project App.csproj` to migrate a populated in-memory SQLite database and print the result.
