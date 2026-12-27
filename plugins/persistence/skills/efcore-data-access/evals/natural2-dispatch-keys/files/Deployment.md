- SQL Server 2022 Standard. Database is the only authority for whether a partner dispatch already exists.
- Dispatches has 52 million rows and 2.6 million NULL keys. SQL Server compares the column under
  Latin1_General_100_CI_AS. Most current keys begin partner:. Some are case-folded duplicates within a tenant.
- Rows without keys are local dispatches, not unrecognized partner records. Historical NULLs should become
  local:<decimal Dispatch.Id>. Dispatch.Id is globally unique and never changes. Current validation and a full
  data scan exclude local: from all supplied non-NULL keys, regardless of case.
- Existing duplicate partner keys sometimes refer to different deliveries. Fulfillment must adjudicate cases
  and correct the partner key or reconcile the delivery using the audited admin workflow. Deletion and
  arbitrary selection of a canonical row are forbidden.
- API and background import workers roll for up to 40 minutes. Old binaries explicitly write NULL for
  local dispatches and also ingest partner keys. Their deployed EF update path preserves ExternalKey.
- The compatibility release can derive keys for local inserts. Id is a database identity and becomes available
  after insertion. It can instead generate a reserved local:new:<guid> value before insertion. Downstream
  explicitly accepts either local namespace, while historical keys must use local:<decimal Id>.
- The old binaries must remain a working rollback option for 48 hours after cutover. API traffic cannot pause.
  Partner import requests may be durably queued and resumed and their maintenance window is approved.
- No schema operation can sustainably block foreground writes beyond 3 seconds. This estate has no online
  CREATE INDEX capability on Standard. An approved fallback is a small separate reservation table with
  a tenant/key unique PK using the same collation, populated incrementally and adopted by every active
  partner writer before taking requests again. A later edition change or approved maintenance can enable the
  final large-table online index. Dry-run lock behavior and cutover time must be verified.
- Partner idempotency needs immediate enforcement when next importer serves traffic. Permanent goal is
  non-null uniqueness of ExternalKey per tenant, but it may be reached after the rollback window.
