# Draw the line through a real workflow

## Locate a capability

Take one recent business change and one disputed transition. List the rules, data, people, tests and releases that moved together. Compare a domain grouping with a technical grouping [FA8]. Strong dependencies are easier to tolerate locally [FA3]. Different meanings of “customer” in billing and support may deserve different models even within one deployable [BM5].

- Name the decision each module owns, its public operations and the facts it alone can change. Keep a rule with the data needed to enforce it. A relay that knows downstream field layouts leaks change through the chain [BM3].
- Separate logical ownership, database server, deployment and team. A single team can own several modules. A shared database can preserve a transaction while schema permissions prevent accidental writes. A fleet of services with common writers and synchronized releases still has one change boundary [BM4] [FA13].
- Test autonomy by changing one rule against deployed consumers, releasing only its owner and stopping it briefly in a safe environment. Who diagnoses and rolls it back? If the bottleneck is a review queue, change contribution rights or automate a check before splitting [BM31] [BM32].

## Choose how others collaborate

Synthesis of [FA2], [FA18], [BM9], [BM11] and [SI4]. Ask when the caller needs a result. A request can use messages and still force the caller to wait.

| Need | Viable interaction | Make the cost visible |
|---|---|---|
| Decision required now | In-process call, or bounded remote request to the authority | Include fan-out, deadlines and dependency failure. Avoid chatty access to internal rows. |
| Work may finish later | Durable command to one logical handler with operation ID and status | Specify admission, expiry, capacity, repair owner and what “accepted” survives. |
| Independent reactions to a fact | Publish after commit to subscribers with independent progress | A fact is past tense. Missing a required reaction needs detection. A minimal ID forces lookup and can see newer state. Rich events replicate sensitive data. |
| Periodic bulk consumption | Versioned published dataset [BM10] | Define snapshot time, completeness, deletion propagation and reconciliation. |

Use choreography when reactions truly proceed independently. If a deadline, compensation or approval spans steps, locate durable process state, timers and recovery responsibility in one explicit workflow owner. Keep domain rules in participants. This trades coordination coupling for visibility [BM16] [FA14]. Trace [duplicate and ambiguous outcomes](data.md).

## Keep old consumers working

Inventory readers, writers, retained events and slow clients. A field can parse and still change meaning [BM13]. Exercise old readers on new payloads, new readers on replay, unknown enum values and defaults. Introduce additive changes only where old clients tolerate them. Prefer expand, migrate, measure old usage, then retire. For unavoidable breaks, isolate the translation or run versions with an owner and removal date. See [migration](migration.md).

If a UI change repeatedly coordinates every team, examine page or feature ownership before adding client-specific gateways [BM29]. Keep a shared frontend where consistency and small-team support outweigh release contention.
