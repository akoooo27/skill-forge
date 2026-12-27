-- Command captured for a failing legacy tenant. SQL Server reports syntax error near '$'.
DECLARE @__selectedCurrencies_0 nvarchar(4000) = N'["EUR","USD"]';
SELECT TOP(500) [i].[Id]
FROM [Invoices] AS [i]
WHERE [i].[Currency] IN (
    SELECT [c].[value]
    FROM OPENJSON(@__selectedCurrencies_0) WITH ([value] nvarchar(max) '$') AS [c]
)
ORDER BY [i].[Id];
