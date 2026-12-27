# LP-1205 finance ledger detail

A finance user exports the selected period for the authenticated tenant. The heading counts all payments in the period. The detail must list all those payments with the vendor's current stored name, including a vendor marked inactive. The endpoint is available to users with the finance export permission. The tenant ID comes from the authenticated request context. Operational search and vendor-picking screens must continue to hide inactive vendors and other tenants. The defect reproduces against a quiescent test database, and this ticket does not change cross-statement isolation.

Support test for tenant 22, all rows within the requested period:

| Payment ID | Tenant ID | Vendor ID | Vendor name | Vendor active |
| --- | --- | --- | --- | --- |
| 518 | 22 | 71 | East Pier Lighting | no |
| 519 | 22 | 96 | Sitka Fencing | yes |
| 520 | 83 | 71 | Narrows Paint | yes |

The heading says 2 and the detail returns only 519. A colleague suggests adding IgnoreQueryFilters to the detail query alone. Another points to EF examples showing how to disable a named filter. The application must stay on the pinned provider release this quarter. Backfilling vendor names into payments is out of scope.
