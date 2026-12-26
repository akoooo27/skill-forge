# Sealproof deployment brief

Sealproof builds evidence packs for packaging suppliers disputing rejected shipments. One application image serves the portal and runs image rendering as background jobs. Accounts share workers and storage infrastructure, with account-scoped access. The existing deployment meets its service targets. Six customers have asked about isolation. Only one has sent a draft addendum. Nobody has signed.

The addendum requires an exclusive execution environment and exclusive storage for that customer's source files, intermediate images and finished packs by the twentieth business day after signature. The shared portal may retain opaque job IDs and status. The same application release can serve every customer. Dedicated infrastructure funding requires a signature. Two engineer-days are available now for experiments in the existing test environment.

Operations estimates ten business days to launch a dedicated copy of the current stack and thirty to ship the first dedicated-worker version. The latter keeps the shared portal and dispatches work to an account's exclusive workers and storage. Both estimates include acceptance checks. Once built, either option can onboard another account within ten business days.

After the first copy is live, Finance will compare keeping dedicated copies with moving the isolated cohort to dedicated workers. In its six-month model, the same number of paying accounts is active throughout. Copies cost $2,400 per account per month. Dedicated workers cost $3,300 per month for shared dispatch plus $900 per account per month and $18,000 once for engineering. The first copy's setup cost is sunk. The model excludes temporary overlap during migration.

For a later cutover, the account's queue must reach zero within twelve minutes of switching. Switching includes three minutes with no completions. Arrivals continue at thirty jobs per minute throughout. Once restarted, the destination guarantees ninety completions per minute while work is queued. A recent drill began with 480 pending jobs. Retries are routine. Customers must see a single published pack per job.
