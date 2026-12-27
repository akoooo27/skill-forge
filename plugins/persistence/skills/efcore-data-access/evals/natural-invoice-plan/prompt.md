The invoice feed went from 30 ms to 1.4 s for our largest tenant. Someone suggested raising the database command timeout. Could you read the material below and recommend the smallest fix you would ship? We need pagination to handle equal timestamps without skipping rows, and the endpoint must stay server-side. This is a read-only investigation.

The 50-item feed lists one row per invoice for a single tenant, excluding deleted rows. The cursor stores the last returned (CreatedUtc, Id), and results are sorted by both fields descending. Id is bigint and unique within each tenant. The invoice EF property for TenantCode is a string, currently configured as Unicode with max length 32. SQL Server invoices.TenantCode is varchar(32), and the supplied tenant codes come from the same ASCII registry used by the database. Shared reference data elsewhere does require Unicode. No schema/index deployment this week.

Recent generated SQL (first-page query omits the cursor expression):

    WHERE TenantCode = @tenant AND IsDeleted = 0
      AND CreatedUtc < @previousCreated AND Id < @previousId
    ORDER BY CreatedUtc DESC, Id DESC
    OFFSET 0 ROWS FETCH NEXT @take ROWS ONLY
    @tenant nvarchar(32)

Actual single execution with cursor, current covering filtered index IX_LiveTenantCreated (TenantCode, CreatedUtc DESC, Id DESC) WHERE IsDeleted = 0:

    Index Scan IX_LiveTenantCreated
      Seek predicates: none
      Predicate: CONVERT_IMPLICIT(nvarchar(32), TenantCode) = @tenant
                 AND CreatedUtc < @previousCreated AND Id < @previousId
      Actual Rows Read: 2,408,071
      Actual Rows: 22
    Sort by CreatedUtc DESC, Id DESC
    Top: 22 actual rows
    Warning: PlanAffectingConvert on TenantCode

Two diagnostic runs on the same snapshot and cursor:

    Change only @tenant binding to varchar(32):
      Index Seek IX_LiveTenantCreated, seek TenantCode = @tenant
      Actual Rows Read: 154, Top actual rows: 22
    Also change cursor expression to a lexicographic comparison:
      Index Seek IX_LiveTenantCreated, seek TenantCode = @tenant
      Actual Rows Read: 163, Top actual rows: 50
      Cursor expression shown under Predicate, not Seek Predicates

The query already projects its DTO and is no-tracking. The fixture near a cursor (2026-05-17 10:30, 900), after tenant/deletion filtering, contains (10:30, 899), (10:30, 901), and (10:29, 950). The diagnostics set only those two indicated changes. Our development DB has too few invoices to see the latency gap. No request to edit files or apply changes.
