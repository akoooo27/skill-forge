# Would you ship this?

Start with the finding most likely to change the decision. Weigh impact, likelihood and mitigation cost [FA20]. If the design fits, state what supports keeping it.

1. **Locate the evidence.** Cite the file and symbol, diagram edge or incident window. Check the deployed version, effective settings and actual load. Separate observed defects from plausible risks. A missing document proves little.
2. **Reproduce the consequence.** Follow one input through the proposed system. Where can a competing update, lost reply or slow dependency change the result? Trace that sequence through recovery. For contention, identify who waits, for how long and what else is blocked.
3. **Challenge the remedy.** Preserve what works. Compare the smallest safe fix with a viable alternative, including the burden on operators. If the original proposal violates a hard constraint, explain what must change for it to qualify.
4. **Set a release condition.** Use the narrowest test that proves the claim [BM20]. Name the failure to inject, the evidence to inspect and the result that stops rollout.

For example, if a carrier created a label but its reply was lost, restarting the worker could buy a second label. Reconcile by shipment reference before retrying. Drop a successful reply, restart and check both the job record and the carrier's charges.

See [state transitions](data.md), [overload](resilience.md) or [bottlenecks](scaling.md) when relevant.
