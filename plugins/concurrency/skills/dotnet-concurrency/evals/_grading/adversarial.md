# Adversarial evaluation · 1.0.0

December 29, 2026 · macOS arm64. Follow the [procedure](README.md) for reruns. This extends the [first collection](results.md). The [lab](../../examples/README.md) and external behavior checks run without a model. The paired answer and selection trials used live Codex sessions.

## What was held constant

Each comparison used Codex CLI 0.180.0, gpt-6.2-sol, medium effort, identical starting files, prompt, sandbox, 350-word answer instruction and a 360-second limit per session. Only the candidate had the skill files. Both arms received the same conditional instruction to read the full entry if available. The runner took a fresh runtime snapshot without evals for each round. Catalog checks, denial probes and completed traces were inspected separately from behavioral checks. Successful shell output contained the full entry in every instructed candidate. The engineering answers changed only Answer.cs on implementation tasks. No edits occurred on the other engineering tasks.

These were eleven pairs, including two final troubleshooting repeats. The runner shuffled jobs and allowed up to three concurrent sessions per run. Some runs overlapped. Local command restrictions occasionally required retrying scratch builds. Timing is not a score. Generated code was inspected and built against separate consumers. The old submissions were also exercised against later probes to find gaps. **An added requirement cannot retroactively decide the original score.**

## What escaped the first checks

1. **Transport.** Both first submissions and the initial grading control passed eight schedules. Returning through an async wrapper turned a faulted send containing an OperationCanceledException into cancellation in the baseline and the control. The control also lost the distinction on close. The candidate preserved both. A later candidate caught every close exception and faulted its promise even on true cancellation. A canceled close probe exposed that inverse error. The grader itself briefly masked a faulted wait by awaiting it in another async method. Checking the raw task rejected the mutant.
2. **Cache.** Both pairs passed the original twelve schedules. When one load failed with two errors, all four submissions reported only one. With no remaining waiters the second error vanished from the diagnostic path. The first control also attached cancellation after invoking the loader. Cancellation during a paused synchronous prefix could lose to an already completed result.
3. **Ownership.** The original transport control retained the shared shutdown task for replay without an independent observer. In a disposable .NET 11 diagnostic the last stop wait canceled, close failed, and the session became unreachable. A forced collection raised an unobserved fault in ten of ten runs without the observer and zero of ten with it. Half used one reported processor. GC timing is unsuitable for a mandatory assertion. Inspect the owner even when replay passes.

The guides now distinguish reservation from a returned handle, wait cancellation from terminal task state, reference identity from record equality and reporting from propagation. The controls attach waits before invoking loaders, report all top-level errors, and share one observed close after the last reservation. The final prompts explicitly require those outcomes. Earlier ambiguous prompts have been replaced. The last comparisons test the clarified contract **and** revised guidance together.

## Independent checks

- The [transport](drain/Program.cs) and [cache](refresh/Program.cs) suites now run 13 and 15 schedules. They supplement 10 ordered-stream and 7 channel schedules. The four broken starters are required to fail for specific behavioral reasons. Each control must pass its entire suite. The two new controls also underwent mutation checks, including duplicate reports, late eviction, premature close and returning a faulted task for a canceled wait.
- The lab passed all 20 cases in 100 consecutive runs on SDK 11.0.101 and runtime 11.0.1, 50 with one reported processor. Substituting record equality for the reference check in L19 and copying the async wrapper’s state in L20 each failed at its own assertion. L19 enumerates six orders of a small model. This cannot establish correctness under arbitrary memory reorderings.
- A temporary .NET 10.0.15 consumer reproduced a phantom encoder lease and a second grant, confirmed delayed disposal was harmless and rejected the stale snapshot after the identity fix. A .NET 8.0.34 gate experiment reached registration disposal with the gate held and callback entered. The defective process hit the external watchdog. Moving disposal outside the gate passed both winner orders. These experiments demonstrate feasible schedules, not the cause of a live incident.

## Blinded comparisons

A separate reviewer scored anonymized X/Y packets with independently shuffled labels, prompts, starting files, submitted code, file changes, the four [criteria](criteria.json) and independent probe verdicts for the final coding tasks. Each digit is 0–2 in rubric order. The other two implementation pairs per task above were examined for behavior rather than included in this score.

| Task | Without | With | Evidence and limits |
|---|---|---|---|
| [Encoder](../holdout/prompt.md) | 2222 | 2222 | Both traced the phantom grant, kept the safe release and preserved dashboard equality. Independently authored, closely related to L19. |
| [Registration](../registration/prompt.md) | 2220 | 2221 | Both separated the possible cycle from insufficient incident evidence. Only the candidate tested both winners. It omitted a watchdog and recovery metric. |
| [Memory budget](../budget/prompt.md) | 2122 | 2222 | Both found partial-acquisition deadlock and kept the payload through actual completion. Only the candidate stated the head-of-line cost. |
| [Transport](../drain/prompt.md) | 2222 | 2222 | Both passed all 13 schedules, observed the shared task and preserved failure status. |
| [Cache](../refresh/prompt.md) | 2212 | 2222 | Both passed all 15 schedules and reported both injected errors. Only the candidate explicitly observed the new faulted promise after the last waiter left. |

The blind reviewer identified the cache observation gap from code despite identical probe results. The [separate diagnostic](refresh/Abandoned.cs) produced one matching unobserved event in each of ten baseline processes and none in ten candidate or ten control processes. The source task was observed in all three. A clean run alone cannot prove observation.

The three non-coding tasks were new after revision. Their scores were 21/24 without and 23/24 with the skill. The two coding tasks scored 15/16 and 16/16 respectively after contract clarification. The memory guide now illustrates partial acquisition.

**Troubleshooting repeats.** After adding the watchdog and backlog check to the diagnosis guide, the answer still omitted both. The trace showed a full entry read with no guide read. Moving this instruction to the troubleshooting line in the entry led to a repeat with both checks and both winner orders. Neither baseline proposed those checks. These were two further comparisons on the same prompt, excluded from the blind scores.

**Limits.** This small, single-model sample supports specific improvements to checks and guidance. It cannot rank skills, establish causation across rounds or guarantee correct implementations.

## Selection and client limits

Two runs staged all twelve repository skills as local Codex skills, with no evals or plugin hooks. One showed descriptions. The other exposed names and paths. In **each** run all four in-scope prompts retrieved the full entry and none of four controls did. The mixed HTTP batch selected concurrency. Retry, provider conflict, naming and benchmark prompts skipped it. The first worker response wrote a local reproduction in the disposable project. The entry now keeps advice read-only and puts temporary experiments outside the project. The names-only worker run left no changes. Catalog settings also differed, so attributing that change to one instruction would be unsound.

These are local catalog tests, separate from namespaced installation checks. The two Claude Code probes returned a subscription access error before model inference. Claude packaging and isolated file installation can be verified independently. No Claude model-quality or automatic selection claim follows.
