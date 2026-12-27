Both slots use the same SQL Server 2022 engine. They are separate processes, each with a single
fixed connection and its own deployment settings. Only the archive slot fails, and only on
nonempty ID lists. The provider upgrade to 8.0.11 is mandatory for this release. Operations
has frozen both databases' actual compatibility settings during the archive certification.
The archive Assets table has 20 million rows. Tenant identity is authenticated.

The failing command did not compile in the archive database. A direct diagnostic OPENJSON
SELECT works in AssetsCurrent and fails in AssetsArchiveApp. The database feature requires
compatibility level 130 or higher. The installed 8.0 provider can select an effective SQL
compatibility level when generating commands; that startup option does not issue ALTER DATABASE.
The EF 9 global opt-out for parameterized collection translation is absent from the pinned
assemblies. The pre-upgrade trace for this same query shows an IN list of numeric values.
