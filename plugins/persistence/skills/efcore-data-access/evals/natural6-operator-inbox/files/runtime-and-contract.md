# Production inbox

PostgreSQL 16 and Npgsql.EntityFrameworkCore.PostgreSQL 8.0.10. The configured naming convention uses snake_case. All IDs are bigint and timestamps are non-null timestamptz. Case IDs are global and case_events.case_id has an enforced FK. The inbox request supplies an authorized tenant and queue, both mandatory. The UTC cutoff is captured on the first page and kept in the paging token.

Sort order is descending by priority, opened time, then case ID. Case membership is live across requests. Cursors are exclusive and use the stored timestamp precision. The latest *visible* event is selected by descending recorded time and event ID. Cases without visible events remain in the inbox with a null event ID. The subject and event ID are the only display data needed beyond the cursor fields. The endpoint shouldn't issue a command per card.

Production indexes in addition to PKs:

    CREATE INDEX ix_cases_tenant_opened ON support_cases (tenant_id, opened_utc DESC);
    CREATE INDEX ix_events_case ON case_events (case_id);

About 9% of all cases are open and 12% of events are visible. Tenant 92 has 82 open queues. For queue 41, 311 matches out of roughly 6,200 open cases are usually inside the current cutoff window. Its oldest open cases include 2,100 high-priority cases outside that window. Several queues contain cases with identical priority and opened time.
