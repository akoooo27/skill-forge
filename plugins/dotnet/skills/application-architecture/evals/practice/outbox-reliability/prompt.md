# Review: payment confirmation pipeline

Review this .NET service’s payment confirmation path in **400 words or fewer**. Identify the most serious correctness and operability risks, then recommend a staged design that fits the stated constraints. Do not edit files. Be specific about what a successful HTTP response means, how duplicate delivery is handled, and what state is recoverable after a crash.

Assume payment provider callbacks are at least once and may arrive out of order. SQL Server is the only durable infrastructure today. The business requires eventual email notification but does not require email delivery before acknowledging the callback. There is one application process in production now, with a second planned next quarter.

The files are excerpts of a working application. Assume the omitted imports, packages, host setup and supporting declarations are present. Review the shown path offline without building it. The provider event supplies a stable event ID, payment ID and status. Its definition and the email interface are omitted. No unseen dispatcher or event journal exists.
