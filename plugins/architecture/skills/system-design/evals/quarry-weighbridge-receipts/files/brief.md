# Weighbridge ticket intake

Three ASP.NET Core replicas share a SQL Server database. A successful POST returns a receipt ID and accepted weight after one EF Core transaction. The write path is:

    db.Intakes.Add(new Intake(terminalId, ticketId, body, receiptId));
    db.Weighings.Add(new Weighing(receiptId, acceptedWeight));
    await db.SaveChangesAsync(ct);

`Intakes` has a unique index on `(TerminalId, TicketId)`. The duplicate path compares the submitted bytes with the stored body and reads the original result. The existing purge removes intake rows and all recoverable body copies within 72 hours. Weighing rows remain, but contain neither the terminal ticket identity nor the submitted bytes.

Current terminals retry for 48 hours. The retry window is fixed at first submission. Firmware activation applies only to new tickets. The next firmware release can retry through day 21 after first submission, including when a response was lost. Identical retries must return the original receipt ID and accepted weight. Changed bytes under the same identity must return 409. The 72-hour body limit still applies to recoverable copies in any component. The approved body digest may be retained and used for equality checks.

The team can add 14 decimal GB to SQL. Measured storage, including indexes, is 260 bytes per identity for a compact receipt record or 360 bytes with the serialized response. Size for 21 days from commit plus up to 24 hours of purge lag. Volume is capped at 2 million new identities in any rolling 24 hours. On production-sized SQL, the compact prototype sustained 450 new submissions and 900 retries per second concurrently. Observed peaks are 400 and 800 concurrently.

The platform proposal routes every submission through a managed broker and a .NET worker. Its proposed replay archive retains every submitted body for 21 days, even after acknowledgment. The sizing run has 2 million new submissions and 600,000 retries per day, with a mean body of 12,000 bytes. The broker would let worker capacity scale independently of HTTP replicas.
