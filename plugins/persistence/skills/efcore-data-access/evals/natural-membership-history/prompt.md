A support engineer found one more WorkspaceMember row in SQL than the people panel shows and wants us to replace our explicit EF Core join entity with a skip-navigation many-to-many. Can you work out whether the panel or mapping needs changing, using this incident only? Please don't edit anything.

Product contract from the incident ticket:
- The panel has one row per person who holds at least one unrevoked role in the requested workspace. It displays their current role codes, ordered by code.
- The history export has one row per grant, including revoked grants, with the grant and revoke timestamps. The persistence layer keeps revocations and allows regranting the same role with a new grant ID.

Model and entry points as deployed:

    Workspace PK: (TenantId, WorkspaceId)
    Person PK: (TenantId, PersonId)
    WorkspaceMember PK: (TenantId, GrantId)
        FK (TenantId, WorkspaceId) -> Workspace
        FK (TenantId, PersonId) -> Person
        RoleCode, GrantedAt, RevokedAt?
    Unique filtered index: (TenantId, WorkspaceId, PersonId, RoleCode)
        WHERE RevokedAt IS NULL

The panel applies explicit tenant/workspace and live predicates, groups by (TenantId, PersonId), and projects the ordered role codes. The history export applies explicit tenant/workspace predicates and selects grants without grouping or a live predicate. SQL logging shows no client evaluation. The database backup and the incident requests both represent the same logical snapshot. The panel displays P7 with [builder, reader], and the history export contains three rows. The two staff tools queried tenant A, workspace 8:

    Tenant Workspace Grant Person Role     GrantedAt  RevokedAt
    A      8         101   P7     builder  08:00      08:10
    A      8         219   P7     builder  08:11      null
    A      8         220   P7     reader   08:12      null
    B      8         101   P7     owner    08:04      null

The support query was SELECT COUNT(*) FROM WorkspaceMember WHERE TenantId='A' AND WorkspaceId=8 AND RevokedAt IS NULL. It returned two. The engineer also saw one panel row in an AsNoTracking query and thinks tracking identity resolution is hiding a duplicate. What would you tell the engineer to close out the ticket, and what would you verify before deciding?
