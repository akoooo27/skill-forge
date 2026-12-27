-- PostgreSQL 16. Parameters are prepared, and EXPLAIN uses the generic plan for this capture.
-- State=2 is literal because the Ready endpoint intentionally never accepts any other state.
SELECT j."Id"
FROM jobs AS j
WHERE j."TenantId" = $1 AND j."LaneId" = $2 AND j."State" = 2
ORDER BY j."ReadyAt" DESC, j."Id" DESC
LIMIT $3;

-- Index definitions
CREATE UNIQUE INDEX jobs_pkey ON jobs USING btree ("Id");
CREATE INDEX ix_jobs_lane_ready ON jobs USING btree ("TenantId", "LaneId", "ReadyAt" DESC);
CREATE INDEX ix_jobs_state ON jobs USING btree ("State");

-- Normalized from EXPLAIN (ANALYZE, BUFFERS), tenant 820, lane 3, take=25
Limit (actual time=119.7..119.8 rows=25 loops=1)
  Buffers: shared hit=32838 read=1920
  -> Incremental Sort (actual time=119.7..119.8 rows=25 loops=1)
     Sort Key: "ReadyAt" DESC, "Id" DESC
     Presorted Key: "ReadyAt"
     -> Index Scan using ix_jobs_lane_ready on jobs (actual time=5.4..119.6 rows=26 loops=1)
        Index Cond: (("TenantId" = $1) AND ("LaneId" = $2))
        Filter: ("State" = 2)
        Rows Removed by Filter: 47410

-- A trial explicit State=2 btree with keys TenantId,LaneId,ReadyAt DESC,Id DESC
-- reduced this capture to 1.2ms warm. A recently busy lane still reported 27 heap
-- fetches on an Index Only Scan. The trial index is not present in production.
