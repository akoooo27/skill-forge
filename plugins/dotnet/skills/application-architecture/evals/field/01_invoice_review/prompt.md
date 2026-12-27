Review this invoice workflow architecture for the team. Give offline advice only: identify the main risks, explain why they matter, and suggest a small set of changes or checks. Do not edit code or ask follow-up questions. Assume the local policy below is authoritative.

Local policy
- Application handlers own use-case orchestration and transaction boundaries.
- Domain entities enforce invariants; infrastructure may implement ports declared inward.
- A use case must not publish externally visible events before its database transaction commits.
- Existing APIs must retain their current response semantics unless a migration is explicitly proposed.

The excerpts are from one request path. Please account for error paths and object ownership, not just the happy path.
