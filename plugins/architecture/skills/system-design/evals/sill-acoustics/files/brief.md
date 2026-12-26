# Report release at Sill Acoustics

We’re opening a four-person building acoustics practice. Staff prepare reports in their usual desktop tools. The new service records partner approval, releases the approved PDF, and gives the client a download page. Staff keep their working files and can re-enter draft records after an outage. Once the service confirms release, that exact PDF and its approval record must survive loss of the primary region. A correction is a new revision. Staff sometimes retry after a browser timeout, and two partners can act on the same revision.

During staffed hours, everyone in the office must regain read access to all confirmed releases within 90 minutes of a regional outage. New releases can wait for the primary region. The client download page and courtesy email can be unavailable during recovery. Email can also be dropped on an ordinary day.

The £72/month primary package is one web app and a managed relational database. In a rehearsal that included storing each report in an independent vault before returning confirmation, it handled 12 simultaneous staff and 60 releases per hour at 1.4 seconds p95. Our two-year forecast is six simultaneous staff and 30 releases per hour. The release target is three seconds p95.

The vault supports atomic create-if-absent for a named bundle, has separate staff credentials, and costs £36/month with a cold restore route. Detection takes up to 20 minutes during staffed hours. In order after detection, the operator needs 10 minutes to start the restore, downloads the forecast 48 GB at a verified minimum of 2 GB/minute, then needs 12 minutes to verify the bundle index and open the read-only folder to staff. Vault service with a warm staff viewer costs £96/month in total and takes eight minutes to verify and open after detection.

One duty partner is available during office hours. Cold drills take 45 minutes per month, warm checks 15 minutes, and partner time costs £48/hour. The partners have budgeted £190/month including that time.
