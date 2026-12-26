# Friday edition pilot

The weekend pilot covers 40 stories from Friday 18:00 through the scheduled Sunday 22:00 handback. Editors and scheduled jobs keep submitting edits, approvals and publishes across both switches. Operations permits one write hold of up to two minutes per switch. Reads stay live. The gateway can durably queue arrivals during each hold at forecast volume and return a pending receipt.

Desk stores one draft and approval per story. Editions stores independent city drafts and approvals. A Desk story imports as one default edition. Divergent city drafts or approvals have no faithful Desk representation. Both systems publish immutable revisions. Every public edition must point to the exact revision approved for that edition. An approval or publish also requires the actor’s current grant for that edition, including when a scheduled job runs. Desk’s native publisher role is story-wide and would admit some actors whose edition grants have been revoked. The edition grant service stays online through handback.

Desk editors and scheduled jobs can already edit, approve and publish. On Friday, Editions will expose those operations on the same stories. A Desk worker in rehearsal finished a publish 11 seconds after gateway routing changed. Workers in either system can commit after a client timeout or lease expiry. Clients and jobs retry with the same operation ID, sometimes after a switch.

The rollout lists three independent intake gates for identity and grant checks, receipt lookup, and routing or queuing. Their order is open. Each database can lock a local authority row and check its epoch in the same transaction as a mutation and its operation outcome. Some workers omit that check today. There is no cross-store transaction.

The proposal keeps a pre-pilot Desk snapshot. Before any Editions content commit, rollback means resuming the fenced Desk state with all terminal operation outcomes preserved. After any Editions content commit, operations requires handback to preserve committed outcomes and public edition state.
