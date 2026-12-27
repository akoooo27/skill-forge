SQL Server 2019. Database audit and client telemetry share operation ID 6d92581b-5804-49de-90f6-6ffb84fc0745.
02:19:09 server committed Dispatch 571 and Outbox 1016 for tenant 26 and parcel JGX-25.
02:19:09 client socket closed before the COMMIT acknowledgment. SQL retry telemetry logged a retriable
connection error and a rerun of the entire delegate.
02:19:10 server committed Dispatch 572 and Outbox 1017 for the same tenant/parcel.
02:19:10 HTTP 201 returned Dispatch 572. Both outbox rows were eligible to publish.

Clients persist an operation ID before sending and reuse it on network or timeout retry.
Within a tenant, identical operation and parcel should always return the same dispatch ID.
Reusing an operation ID for another parcel is a conflict. Distinct operation IDs for the
same parcel are allowed. The tenant is taken from authentication, and Parcels have already
been normalized before calling Create. Each request has a scoped context. Each dispatch
has one creation outbox row; publisher delivery semantics are handled separately.
