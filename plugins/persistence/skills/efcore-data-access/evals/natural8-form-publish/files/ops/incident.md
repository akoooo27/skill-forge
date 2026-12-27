# FORM-644
Production uses SQL Server 2022 with READ COMMITTED SNAPSHOT enabled. Each request has a scoped context. The form editor already sends the current version ID it saw, or null for a new form.

In a recorded overlap, both requests read current version v1, with two distinct draft IDs. Both returned 204, both drafts got PublishedAt timestamps, and the later save left the pointer on v3. The SQL trace shows the form UPDATE's WHERE matched only TenantId and Id.

Publish is the only operation that changes either CurrentVersionId or PublishedAt; the pointer never goes back to a previously published version. Draft creation always allocates a new ID. Draft versions cannot be deleted through any deployed path. Published timestamps are historical facts and may not be set for a rejected publish. Exactly one publish can advance a given expected pointer. The initial null counts as an expected pointer.
