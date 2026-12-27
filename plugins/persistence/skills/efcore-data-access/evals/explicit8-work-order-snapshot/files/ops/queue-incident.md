# MAINT-191
The deployed database is PostgreSQL 16. Queue requests run at the PostgreSQL default read committed, with no ambient or explicit transaction. Automatic retries are disabled. A write that changes work-order status and revises tasks saves both in the same database transaction. The API must reflect a single point in time per response, but can use a new snapshot on each request.

The old sibling join caused 900 result rows for a single work order with 30 tasks and 30 materials. The split path reduced network volume and now logs three statements. The captured paged root and child queries place ORDER BY "LastTouched" inside the page selection before applying LIMIT/OFFSET. Only the outer child order also includes root keys. After batch imports, many orders share LastTouched, including groups that straddle page boundaries. The affected screen starts at offset 30.

In a separate overlap, a response showed the old status with the new task list following a concurrent status-and-tasks update. The UI allows arbitrary offset navigation and must show both complete collections. A secondary order within timestamp ties is acceptable.
