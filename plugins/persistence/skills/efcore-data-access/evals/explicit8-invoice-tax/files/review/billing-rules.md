# FIN-208
Production PostgreSQL 16 has a primary-key index starting with tenant and invoice. A consolidated invoice can exceed 200,000 lines. Line tax is stored as a numeric(18,6); the service has a business limit that bounds invoice totals within .NET decimal range.

Existing issued invoices are the contract. Round each line to cents with the existing midpoint convention, then sum. Credit notes use negative line taxes. Invoices without lines return zero. Common test inputs include 1.005000, 1.015000, -1.005000, -1.015000, 1.004999 and 1.005001.

The QA SQLite preview uses Microsoft.EntityFrameworkCore.Sqlite 8.0.11 and still calls Existing. Its passing fixtures use four-decimal examples with no exact half-cent ties. No environment runs the proposed calculation in production yet.
