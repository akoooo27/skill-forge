# Choose by the change that matters

**Direct evidence** [F1] [F2] [F3] [F6] [B1] [B2] [X1]. Requirements and existing constraints shape the trade-offs. A technical split groups expertise and tools. A domain split can keep a change with one team. Related state and behavior can still be entangled across physically separate components.

## Derived decision procedure

1. Write down one operation as a promise to its caller. For each step capture the authoritative state, forbidden outcome, actor allowed to decide, last reversible step and when the caller needs an answer. Include jobs, imports and manual corrections. If a requirement says both “confirm offline” and “never exceed shared availability”, identify the missing allocation guarantee. Offer a pending request or decline until authority is reachable. Don't silently weaken confirmation.
2. Collect evidence about change. Follow a recent diff and the next expected feature. Which rules and callers change together? Which owners must coordinate releases, edit a common type or agree on the meaning of a status? A shared identifier, a shared mutable row and a shared decision have different consequences. Find an actual example of the cost. Frequency, distance and fan-out matter more than a count of files.
3. Sketch candidates below. Hold fixed the same invariant, consistency window, tech stack, team capacity, deadline and deployment. Discard any that cannot keep the promise. Compare work touched per likely change, failure recovery, dependency restrictions, coordination and test cost. State the biggest disadvantage of your choice. Prefer the least machinery that satisfies the constraints. If one assembly works, omit optional project splits from the proposed graph.
4. When proposing new code boundaries, draw separate arrows for compile-time references and the runtime call path. When evidence is incomplete, defer the split and name one concrete change that would test the proposed grouping. Show who writes each record. For a consequential choice record status, context, decision and consequences [G0]. Add a rejected alternative, a measurable revisit trigger and the check that protects the decision. Skip a permanent record for trivial details.
5. For a phased proposal name what changes and what stays reversible in each period. If there is no realistic environment for a full rehearsal, replay approved inputs against a copy or compare read-only outputs. Identify the remaining uncertainty, the smallest safe release and the result that would halt it. Sum effort across all concurrent workstreams against the same budget. For every measure include the observation period, owner and threshold.

| Pressure | Candidate to try first | Cost or disqualifier |
|---|---|---|
| Small admin list, one owner, ordinary validation | Keep a single host, direct feature operations and the existing store. Start with one tested rule. | Technical changes touch the feature. Revisit if multiple paths start enforcing the same policy differently. |
| Stable layers isolate a volatile provider | Retain the layers if the provider can change behind one boundary [F4]. | For a one-field edit trace every pass-through and mapping. Collapse hops that protect nothing. |
| Independent operations repeatedly conflict in shared services | [Group one change](slices.md) across the stack. | Local variety requires refactoring skill. Keep authoritative rules together even when views differ. |
| Complex decisions used by several callers, unstable gateways | Protect policy behind [an application operation and selected ports](edges.md). | Extra mapping, contracts and assembly edges. A simple read may bypass the write model. |
| Multiple vocabularies, data owners and cadences, one release | Try [modules](modules.md) inside one process. | Private data complicates reports. If two owners must always lock the same state, first revisit the split. |
| Already independently deployed | Choose the smallest [service interior](service.md) that survives its delivery contract. | Internal layers cannot give independent release if consumers rely on storage details. |

## Check a small decision

For each candidate, trace one change through both the ordinary caller and any alternate writer. Show what code must change, who coordinates it and which failure remains. Explain what the smallest option gives up. A single assembly can make isolation harder to enforce even when it shortens the change.

For example, an operator and a scanner can both claim an unused locker. Compare the paths `Minimal API → ClaimLocker → Store` and `scanner job → ClaimLocker → Store` with a second implementation of the rule in the job. Pause both requests after they observe the same vacancy, let the job commit and resume the API. Inspect the two responses and committed assignments. The job succeeds, the API reports a conflict and one assignment exists. Reverse the order. A useful design check is to change the eligibility rule in a scratch copy and inspect the diff for duplicated edits.

## Original comparison

One maintainer has two days to add a delivery note to a parts register. One request edits one record. Keeping the existing form and write operation touches a form, a column and a test. A separate domain assembly adds a contract and conversion without isolating a second caller or a decision. Keep the form flow. If a nightly import later bypasses a mandatory release rule, first route both through one decision. Extract an assembly only if access must be restricted or consumers need an independent dependency.

A team asking for microservices because releases collide may need fewer shared edits. Measure cross-team changes after isolating one capability in process. Independent deployment, markedly different operating constraints or sustained release contention justify a separate system-level comparison. A naming preference does not.
