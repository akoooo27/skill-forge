Observed in a SQL Server 2019 integration snapshot:
- Branches (Id, OrgId, BranchCode, Retired) = (130, 7, HQ, 1), (141, 9, HQ, 0), (170, 7, Field, 0).
- LedgerEntries (Id, OrgId, BranchCode, Amount) = (2001, 7, HQ, 10.7500),
  (2002, 7, NULL, 20.0000), (2003, 7, Field, 90.1250).
- Entry 2001 for org 7 displayed the active org 9 HQ as its branch. The joined capture uses only equality
  on BranchCode and filters the joined branch source on Retired=0.
- A local hotfix of the relationship's key predicates made entry 2001 retain its amount but show a blank
  branch. Entry 2002 should show a blank branch and remain visible.
- The billing detail must show the original same-organization branch even after retirement. The picker
  must exclude retired branches and remain tenant-scoped. Existing contexts can have warm tracking state
  on other paths. This read endpoint may choose no tracking. No tenant global filter is installed.
- Branch.Id is global immutable DB identity. OrgId+BranchCode is a stable alternate identity used by the
  partner's FK. BranchCode is case-sensitive, and distinct codes can differ only by case.
- Code assignment and retirement are done by partner writes. Do not synthesize BranchId, rename columns,
  convert NULL codes to placeholders, or allow deletes to cascade in this model.
- Relevant EF behavior for this provider/version: any null part makes a composite FK null for relationship
  matching. IgnoreQueryFilters on a query disables all model query filters for that query. A tracking context
  can keep navigation fixup from previously loaded entities.
