# Pick the artifact that removes ambiguity

These are optional, original formats. Keep only fields useful to the next decision. Match the project's notation and level of detail.

- **System context.** Show people, the system as one box and external authorities. Label each arrow with purpose and direction. Mark trust and geographic boundaries.
- **Component view.** Zoom into one box. Group by deployment or failure domain and give a legend. Label request, reply, event and replication separately. Show who writes each store, where state persists and which dependencies are optional.
- **Sequence.** Follow one operation ID from request through commit, acknowledgment and visible result. Use alternatives for timeout, denial and replay. Place durable steps before any promise that depends on them. Show whether a retry reuses the identity.
- **Ownership matrix.** One row per operation with invariant, authoritative writer and key, transaction scope, readers and allowed age, partition behavior and repair owner.
- **Capacity table.** One row per constraint with input status, window, formula and units, baseline and peak, adverse case, tested limit, headroom and next measurement.
- **Decision record.** Title, status, owner and date. State the forcing constraint and alternatives on shared criteria. Record choice, sacrifices, rejected options, test, reversal trigger and links to evidence. Preserve the original rationale when superseding it.
- **Risk register.** Evidence, trigger, impact, likelihood and confidence, containment, residual exposure, owner and verification date.
- **Roadmap.** For each independently useful increment name the prerequisite, owner, success measure and window, rollout cohort, stop signal, recovery and retirement work.

For Mermaid, prefer stable short node IDs and quoted labels. Put protocol and data direction on edges. Keep one level of abstraction per view. Trace every arrow back to a written interaction. Check the diagram implies no second writer, hidden synchronous dependency or early acknowledgment. See the [worked example](examples/dispatch.md).
