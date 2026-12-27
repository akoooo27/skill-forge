# Review: tenant-scoped reporting

Review the supplied data-access path for a multi-tenant .NET SaaS. In **400 words or fewer**, advise the team about the highest-risk architecture and operational issues, how to address them incrementally, and what must be verified before rollout. Do not edit files. Avoid generic advice that is not tied to the fixture.

Assume tenants share one SQL Server database, a request can be malicious or malformed, and an internal background export runs without an HTTP request. Existing rows have a TenantId column, but historical data quality has not been audited. The report endpoint is reachable by any authenticated user.

The files are excerpts of a working application. Assume the omitted imports, packages, host setup and supporting declarations are present. Review the shown path offline without building it. The export is intended to include only the requested tenant’s non-deleted invoices. No additional policy, data filter or authorization check is applied beyond what is stated.
