# Dispatch board baseline
PostgreSQL 16, 30 million scan rows overall. The p95 page is 2.6 seconds for the largest tenant. The trace for a full page records 121 SQL commands. A sampled scan lookup plan shows a bitmap heap scan, a filter on BoardVisible, then a top-N sort. The parcel lookup uses the primary key and accounts for under 4ms in the sample.

The inline card must still show every parcel in the page, including those with zero visible scans. The hand scanner can upload two events with identical timestamps. The greater ScanId wins for display if the timestamps tie. Continue the cursor using the last displayed ParcelNo. Use the timestamps stored for the scan, since a later arrival can be for an earlier event.
