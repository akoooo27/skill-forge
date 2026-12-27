# Daily receipt volume

The dates in a request are a start-inclusive, end-exclusive range of one to 31 days on the facility calendar. Return every requested date in increasing order, including dates with zero receipts. Each receipt counts once for the facility owning it. The API validates both facility authorization and dates from 2024 through 2030. Facility 18 is Europe/Berlin and facility 23 is America/New_York. These are the only supported zones. No supported local midnight is ambiguous or skipped in this date range. Regular daylight-saving gaps and repeats occur inside the day. The Linux hosts and database are pinned to matching IANA timezone data. Each facility's zone has been fixed since the start of reporting.

Deployment: EF Core 8 and Npgsql.EntityFrameworkCore.PostgreSQL 8.0.8, PostgreSQL 16, snake_case naming convention. The application runs in UTC. Connection TimeZone is UTC. The provider binds a UTC DateTime as timestamptz; binding a Local or Unspecified DateTime to a timestamptz parameter fails here. PostgreSQL timestamptz stores instants. Its AT TIME ZONE operator on a timestamptz yields the local wall-clock timestamp without timezone for the named zone.

The receipts table has 94 million rows. The composite btree below was deployed last year. Typical facility-day reports cover 20,000 to 90,000 receipts. Aggregate on the server. Pulling all matching receipt timestamps into the reporting process crosses the response memory budget.

    CREATE INDEX ix_receipts_facility_arrived ON receipts (facility_id, arrived_utc);
