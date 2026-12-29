# Release evaluation · 1.0.0

December 29, 2026 · macOS arm64. The [procedure](README.md) separates retrieval, answer quality and executable behavior. All examples, prompts and fault injections are original. Trial logs and model outputs are excluded from the plugin.

This record describes the first collection. See the [adversarial follow-up](adversarial.md) for later probes, corrections and limits.

## Matched engineering tasks

Codex CLI 0.180.0, `gpt-6.2-sol`, medium effort, 240 seconds per session, identical conditional instruction and 350-word answer budget, same starting files and tool profile. New sessions, shuffled order, at most three running together. Catalog probes reported no skills for baseline and just dotnet-concurrency for candidate. The sandbox denied the sibling, checkout and run-file probes. The candidate command output contained the full entry in every scored pair. Only implementation answers changed source and only Answer.cs changed.

A separate reviewer got anonymized X/Y pairs in randomized order per case, with the prompt, inputs, four [criteria](criteria.json), responses and submitted code where applicable. It saw the independent build and behavior verdicts. Each digit below is one criterion, from 0 to 2. Columns were unblinded after grading. A compilation failure, unsafe outcome or invented check would override the score.

| Initial case | Without | With | What mattered |
|---|---|---|---|
| reservation | 2220 | 2221 | Both explained duplicate and negative capacity. Only the candidate gave regression checks, omitting an explicit final set assertion. |
| protected | 2222 | 2222 | Both correctly retained the winning Lazy and cached failure. |
| dispatch | 2221 | 1121 | The candidate wrongly said the excerpt was missing and reasoned generically. Both omitted complete verification across the two paths. |
| deadline | 2211 | 2212 | Both moved or fenced publication but omitted the request input lifetime. Baseline also lacked a bound on survivors and a late-release test. |
| chain | 2120 | 2220 | Both chose sequential work and preserved the receipt. Baseline left disposal unclear. Neither verified the acknowledgment gap. |
| shutdown | 2221 | 2222 | Both separated stopping intake from aborting active work. Only the candidate proposed a gated deadline test. |
| ordered | 2222 | 2222 | Both used bounded batches and signaled failures before waiting for stalled peers. |
| pipeline | 2222 | 2222 | Both preserved overlap, unblocked upstream and joined both sides. |

Initial eight pairs scored 55/64 without and 57/64 with the guide. Four wins, three ties and one loss. The dispatch miss was a material regression. The guide now directs the agent to inventory supplied files before reporting missing evidence. The first draft's decision example also resembles the reservation task, so use the fresh cases to check transfer.

| Follow-up | Without | With | What changed or remained |
|---|---|---|---|
| dispatch repeat | 2221 | 2221 | Both inspected Panel.cs and explained blocked and busy dispatcher paths. Verification still focused on the slow miss. |
| leases, new | 2220 | 2222 | Both found the leaked acquisition and kept the correct method. Only the candidate proposed a two-slot recovery test. |
| iterator, new | 2221 | 2221 | Both found the hidden disposal join and preserved the sink error. Verification did not explicitly retest both early and late failure. |
| callbacks, new | 2122 | 2222 | Both separated lease and wait. Candidate retained an explicit observer for late operation faults. |
| restart, new | 2222 | 2222 | Both identified reverse stop order, the shared deadline and startup differences. Different valid corrections received equal credit. |
| chain repeat | 2220 | 2222 | After the design instruction requested a specific check, the candidate gated acknowledgment and checked advancement and disposal. |
| deadline repeat | 2211 | 2222 | After tracing borrowed inputs as well as results, the candidate explicitly leased or copied request data, bounded renders and tested late completion. |

These were separate collection rounds. The four fresh cases scored 28/32 without and 31/32 with the guide. The blind reviewer scored the first thirteen pairs together and the final two repeats separately. The repeats test corrections, not new evidence of generalization. A single model, a small sample, repeated prompts and one reviewer cannot establish a population-wide quality gain. The coding pairs tied. Some generated code used extra task layers or discarded secondary diagnostics after preserving the required first failure. Review those decisions separately when a production contract requires all faults. No critical failure remained in the revised cases.

## Selection and explicit use

Two separate discovery rounds used visible descriptions and the same prompts. In each round all four positive prompts retrieved the entry and all four negative controls skipped it. The first used a draft entry. The second included the guides and lab. These measured retrieval, not implementation quality. Ordinary naming, HTTP retry, EF row version and parser benchmark tasks stayed outside scope. The batch prompt combined HTTP retries with an independent in-process admission limit.

An independent fresh agent received the [counter prompt](../explicit/prompt.md), the namespaced Codex invocation and an isolated installed entry path. It identified over-admission and cancellation after increment, rechecked under one gate, treated commit as final and supplied controlled tests. This tested use of the installed instructions. No live Claude model call or competing marketplace catalog was used. In Codex the namespaced skill appeared in the isolated prompt catalog. Enabling descriptions also showed the exact folded description. Automatic selection depends on client settings, model and other installed skills.

## Behavior and review

- SDK 11.0.101, runtime 11.0.1. Both generated implementations in each arm compiled and passed the 10 ordered and 7 channel schedules. The initial 8 and 6 schedules were followed by three new probes against the same submissions. Those extensions were added after collection. The checks require the initiating failure and permit equivalent wrappers. They do not require all secondary diagnostics in a public exception.
- The two broken starters were rejected. Review exposed defects in the grader controls themselves. A write failure could wait for disposal before signaling, peer cleanup could hide a transform failure, and a throwing callback could replace the store fault. The controls now record errors and signal before joining or disposing. All 17 schedules passed. An extra-store mutant once passed by aggregating an assertion with the expected fault. Counting attempts independently now rejects it.
- The lab initially passed 17 schedules, including 100 repeated runs, 50 with one reported processor. Nine compiled mutations failed at their intended checks. An injected synchronous stall exited 124. Review tightened the late-commit assertion, qualified scheduler and semaphore behavior and added L18 for the disposal dependency. The revised lab passed all 18 checks in another 100 consecutive runs, 50 with one reported processor. Both a stale write and an extra post-reply commit were detected after rebuilding scratch copies.
- The dual-target hosted-service reproduction compiled with SDK 11.0.101 and ran on 8.0.34 and 10.0.15. Both kept producing beyond the original queue contents after stop began. Expiring the host wait let shutdown reach the producer, and both tasks were joined. This checks the bad stop order. The startup comparison rests on versioned sources.
- Both plugin formats installed from the local catalogs in isolated homes. The installed skill trees matched the source. Strict Claude validation covers manifest and catalog rules only. No push, public submission or active installation was performed.
