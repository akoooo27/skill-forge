- 140M historical jobs. State 2 averages 0.4% of rows and 0.03% in this lane during daytime.
- The query is 93% of dashboard reads. The supervisor's separate status endpoint genuinely binds a state
  parameter, sees widely varying state cardinality, and has no current latency issue. Keep it generic.
- Single-lane maximum take is 25. Equal ReadyAt values occur because the queue driver rounds to a second.
  Keep newest order and deterministic tie order. Only Id is displayed here.
- Another report does range scans across every state within a lane using ix_jobs_lane_ready.
  ix_jobs_state services the hourly repair report. Both have had reads in the last day.
- Status transitions are the write hot path and the operations team sharply limits index footprint.
  Owners allow concurrent index builds. The release system may run a nontransactional migration step.
- PostgreSQL partial indexes require the query predicate to imply the index predicate when planning occurs.
  A generic plan cannot assume a given value for a bind parameter. A heavily updated table does not
  consistently have all-visible heap pages.
