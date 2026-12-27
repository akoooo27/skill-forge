One daily export contains up to three deliveries per carrier for the interval [startUtc, endUtc). Only rows with priority of at least 90 qualify. Rank by highest priority and then smallest Delivery.Id. A medical delivery gets 120 priority points in addition to its minutes late. Consumers do not require a particular order between carriers. The database contains roughly three million deliveries per day and roughly 400 carriers. Worker memory limit is 256 MiB and the database should return only the selected rows.

EF Core 8.0 on SQL Server 2019. There is an index starting with CompletedUtc. Priority is an ordinary static C# helper with no configured translation. EF allows client evaluation of an unsupported expression only in the final projection, and throws when an unsupported expression appears in a filter. Translation of grouped per-key limits depends on the LINQ shape. The provider supports SQL ROW_NUMBER and parameterized SQL queries projected into unmapped scalar-property CLR types. MinutesLate can theoretically reach Int32.MaxValue.

Production error:

    The LINQ expression '... .Where(d => DailyExport.Priority(d) >= 90)' could not be translated.

A proposed change inserts AsEnumerable() after the date filter and does the rest in process. No benchmarks or correctness tests accompany it.
