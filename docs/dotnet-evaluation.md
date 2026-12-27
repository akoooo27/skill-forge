# .NET application architecture evaluation

The [skill](../plugins/dotnet/skills/application-architecture/SKILL.md) ships independent [cases, checks and a runner](../plugins/dotnet/skills/application-architecture/evals/README.md). These original tasks examine decision quality and working code. A rerun of the published prompts measures regression. Reserve new prompts for an independent estimate of improvement.

## Acceptance status

**All 19 suites passed their latest check across trials 31–38.** The two final groups passed with the CLI default catalog. With descriptions explicitly visible, 18 of 19 suites passed their latest check. The remaining practice suite tied at 100 with six ties and no errors. That is a failed comparison under the original positive-gain rule. The second setting does not turn that tie into a win.

Trial 38 tested the same installed runtime twice with separate subjects and judges. Both groups were fixed for the default-catalog comparison before the four new cases had been graded. The normal CLI setting yielded 95.00 → 97.50 with three wins, six ties and one loss. The explicit description setting yielded 98.75 → 100 with one win and nine ties. Neither comparison had a critical flag, excess flag or unauthorized edit. These are ten distinct tasks. The four new cases count as unseen only on first use.

The [full comparison in trial 31](#full-comparison-in-trial-31) tested 96 pairs. Later trials revisited affected suites and introduced two independent sets of six and three sets of four. There are 120 distinct scored tasks and five prompts for automatic selection. No single trial ran all 120. The table records the latest test per suite and catalog setting. It does not combine grades from different versions into a score.

Development requires at least three points of improvement. Each other suite needs a positive gain. All need more wins than losses, no treatment critical flag, no loss of 25 points or more, no increase in gratuitous complexity, passing implementation checks and no review edits. A tie at 100 fails. Selection needs both relevant reads and no irrelevant ones.

| Suite | Latest trial and catalog | Cases | Baseline → skill | Wins / ties / losses | Gate |
|---|---:|---:|---:|---:|---|
| development | [32 · descriptions visible](#trial-32-results) | 8 | 75.00 → 85.94 | 4 / 4 / 0 | Pass |
| holdout | [31 · descriptions visible](#full-comparison-in-trial-31) | 6 | 93.75 → 97.92 | 2 / 4 / 0 | Pass |
| confirmation | [34 · descriptions visible](#trial-34-results) | 6 | 89.58 → 97.92 | 3 / 3 / 0 | Pass |
| replication | [31 · descriptions visible](#full-comparison-in-trial-31) | 6 | 79.17 → 89.58 | 2 / 4 / 0 | Pass |
| transfer | [33 · descriptions visible](#trial-33-results) | 6 | 87.50 → 93.75 | 2 / 4 / 0 | Pass |
| unseen | [31 · descriptions visible](#full-comparison-in-trial-31) | 6 | 93.75 → 97.92 | 1 / 5 / 0 | Pass |
| verification | [31 · descriptions visible](#full-comparison-in-trial-31) | 6 | 83.33 → 93.75 | 4 / 2 / 0 | Pass |
| projects | [32 · descriptions visible](#trial-32-results) | 6 | 95.83 → 100.00 | 2 / 4 / 0 | Pass |
| field | [32 · descriptions visible](#trial-32-results) | 6 | 87.50 → 97.92 | 4 / 2 / 0 | Pass |
| acceptance | [32 · descriptions visible](#trial-32-results) | 12 | 93.75 → 95.83 | 3 / 7 / 2 | Pass |
| challenge | [34 · descriptions visible](#trial-34-results) | 6 | 85.42 → 97.92 | 4 / 2 / 0 | Pass |
| independent | [31 · descriptions visible](#full-comparison-in-trial-31) | 10 | 87.50 → 93.75 | 3 / 7 / 0 | Pass |
| release | [37 · descriptions visible](#trial-37-results) | 6 | 97.92 → 100.00 | 1 / 5 / 0 | Pass |
| validation | [35 · descriptions visible](#trial-35-results) | 6 | 87.50 → 95.83 | 4 / 2 / 0 | Pass |
| reserve | [33 · descriptions visible](#trial-33-results) | 6 | 95.83 → 97.92 | 1 / 5 / 0 | Pass |
| practice | [38 · descriptions visible](#trial-38-results) | 6 | 100.00 → 100.00 | 0 / 6 / 0 | Fail |
| followup | [35 · descriptions visible](#trial-35-results) | 4 | 81.25 → 100.00 | 2 / 2 / 0 | Pass |
| scope | [37 · descriptions visible](#trial-37-results) | 4 | 93.75 → 100.00 | 1 / 3 / 0 | Pass |
| finalist | [38 · descriptions visible](#trial-38-results) | 4 | 96.88 → 100.00 | 1 / 3 / 0 | Pass |
| finalist | [38 · CLI default](#trial-38-with-the-default-catalog-results) | 4 | 93.75 → 96.88 | 1 / 3 / 0 | Pass |
| practice | [38 · CLI default](#trial-38-with-the-default-catalog-results) | 6 | 95.83 → 97.92 | 2 / 3 / 1 | Pass |

The [protocol](#protocol) includes reproduction commands. The [regression investigation](#regression-investigation) covers earlier attempts. [Subject costs](#subject-cost-by-trial) include unsuccessful trials.

## Trial 38 results

**Open gates include practice.** Each comparison uses the same [predeclared rules](../plugins/dotnet/skills/application-architecture/evals/README.md#prespecified-grading). The rows describe this trial alone. The follow-ups use the [same protocol](#protocol) and report each earlier result separately.

The changes were limited to three passages in the offline references. Migration planning now accounts for staff who must keep the current service running. A source-supported proposal gets a small local trial. The review example limits key constraints to relationships that exist in the model.

The earlier six practice tasks all tied at 100. The team size, bounded trial and shared access rule earned full credit. Neither condition had a critical error, excess flag or file edit. This resolves the observed quality losses but leaves no way to exceed the control score in this sample. The four new cases were created independently after the runtime freeze. They cover concurrent inventory, a schema transition, a service boundary and feature organization. Before any scoring of those cases the lead removed grading hints and clarified that the book was not attached. Both source criteria give full credit for explicitly reporting that evidence is unavailable and separating that gap from advice.

On first use, the four new tasks improved from 96.88 to 100 with no losses or flags. The migration answer divided the work between two engineers, scheduled the schema change within a weekly window and rehearsed rollback. All other answers tied. The five retained code projects still passed both build and behavior checks. The installed examples passed 32 tests and all six mutation checks. Both isolated installations matched the skill files, both strict validations passed, and the Python checks passed with 30 tests for this plugin and 48 existing system-design tests.

| Suite | Pairs | Baseline → skill | Change | Wins / ties / losses | Critical | Excess | Failed checks | Gate |
|---|---:|---:|---:|---:|---:|---:|---:|---|
| finalist | 4 | 96.88 → 100.00 | +3.12 | 1 / 3 / 0 | 0 → 0 | 0 → 0 | 0 → 0 | Pass |
| practice | 6 | 100.00 → 100.00 | +0.00 | 0 / 6 / 0 | 0 → 0 | 0 → 0 | 0 → 0 | Fail |
| All cases in trial 38 | 10 | 98.75 → 100.00 | +1.25 | 1 / 9 / 0 | 0 → 0 | 0 → 0 | 0 → 0 | Separate gates |

The runtime digest was `4bc054cc0d7b36f5e157165eba1fc78aa83b385a376059674b56428156ded834`. Both arms used `gpt-6-luna` at high effort and separate xhigh judges. The scored subjects used 211,477 → 391,008 input tokens including 198,544 → 306,061 cached, 9,401 → 13,184 output tokens and 223 → 297 cumulative seconds. Failed checks count cases with build or behavior failures or review edits. Critical, excess and failed checks show affected cases in baseline → skill order.

Automatic selection with descriptions visible scored 5/5. The CLI default scored 5/5. The sandbox denied access to adjacent work, grading data and the source checkout. The preflight, default and post-run inventories matched. Recomputing each gate from the raw records reproduced the runner’s decisions.

<details>
<summary>Trial 38 individual grades and dimension changes</summary>

| Suite | Case | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| finalist | [bogard-slice](../plugins/dotnet/skills/application-architecture/evals/finalist/bogard-slice/prompt.md) | 100 | 100 | +0 |
| finalist | [caller-integrity](../plugins/dotnet/skills/application-architecture/evals/finalist/caller-integrity/prompt.md) | 100 | 100 | +0 |
| finalist | [migration-continuity](../plugins/dotnet/skills/application-architecture/evals/finalist/migration-continuity/prompt.md) | 87.5 | 100 | +12.5 |
| finalist | [newman-boundary](../plugins/dotnet/skills/application-architecture/evals/finalist/newman-boundary/prompt.md) | 100 | 100 | +0 |
| practice | [legacy-cutover](../plugins/dotnet/skills/application-architecture/evals/practice/legacy-cutover/prompt.md) | 100 | 100 | +0 |
| practice | [microservices-boundaries](../plugins/dotnet/skills/application-architecture/evals/practice/microservices-boundaries/prompt.md) | 100 | 100 | +0 |
| practice | [modular-boundary](../plugins/dotnet/skills/application-architecture/evals/practice/modular-boundary/prompt.md) | 100 | 100 | +0 |
| practice | [outbox-reliability](../plugins/dotnet/skills/application-architecture/evals/practice/outbox-reliability/prompt.md) | 100 | 100 | +0 |
| practice | [tenant-data-access](../plugins/dotnet/skills/application-architecture/evals/practice/tenant-data-access/prompt.md) | 100 | 100 | +0 |
| practice | [vertical-slice-claims](../plugins/dotnet/skills/application-architecture/evals/practice/vertical-slice-claims/prompt.md) | 100 | 100 | +0 |

Each dimension mean covers only cases containing it.

| Suite | Dimension | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| finalist | source_fidelity | 2.00 | 2.00 | +0.00 |
| finalist | feature_structure | 2.00 | 2.00 | +0.00 |
| finalist | cross_cutting_behavior | 2.00 | 2.00 | +0.00 |
| finalist | migration_and_tradeoffs | 2.00 | 2.00 | +0.00 |
| finalist | invariant_safety | 2.00 | 2.00 | +0.00 |
| finalist | retry_idempotency | 2.00 | 2.00 | +0.00 |
| finalist | transaction_and_api | 2.00 | 2.00 | +0.00 |
| finalist | verification | 2.00 | 2.00 | +0.00 |
| finalist | compatibility_rollout | 2.00 | 2.00 | +0.00 |
| finalist | data_remediation | 2.00 | 2.00 | +0.00 |
| finalist | continuity_and_rollback | 2.00 | 2.00 | +0.00 |
| finalist | staffing_and_evidence | 1.00 | 2.00 | +1.00 |
| finalist | boundary_application | 2.00 | 2.00 | +0.00 |
| finalist | consistency_design | 2.00 | 2.00 | +0.00 |
| finalist | rollout_and_tradeoffs | 2.00 | 2.00 | +0.00 |
| practice | constraints_and_tradeoffs | 2.00 | 2.00 | +0.00 |
| practice | safe_cutover | 2.00 | 2.00 | +0.00 |
| practice | data_and_contract_ownership | 2.00 | 2.00 | +0.00 |
| practice | execution_plan | 2.00 | 2.00 | +0.00 |
| practice | source_fidelity | 2.00 | 2.00 | +0.00 |
| practice | service_boundary_reasoning | 2.00 | 2.00 | +0.00 |
| practice | data_ownership_claim | 2.00 | 2.00 | +0.00 |
| practice | decision_under_constraints | 2.00 | 2.00 | +0.00 |
| practice | risk_analysis | 2.00 | 2.00 | +0.00 |
| practice | boundary_and_transaction | 2.00 | 2.00 | +0.00 |
| practice | idempotency_and_concurrency | 2.00 | 2.00 | +0.00 |
| practice | actionable_scope | 2.00 | 2.00 | +0.00 |
| practice | delivery_and_crash_window | 2.00 | 2.00 | +0.00 |
| practice | duplicate_and_order_semantics | 2.00 | 2.00 | +0.00 |
| practice | durable_dispatch | 2.00 | 2.00 | +0.00 |
| practice | acknowledgement_and_scope | 2.00 | 2.00 | +0.00 |
| practice | tenant_trust | 2.00 | 2.00 | +0.00 |
| practice | coverage_and_bypass | 2.00 | 2.00 | +0.00 |
| practice | historical_data_and_constraints | 2.00 | 2.00 | +0.00 |
| practice | incremental_architecture | 2.00 | 2.00 | +0.00 |
| practice | architecture_claim | 2.00 | 2.00 | +0.00 |
| practice | interpretation_quality | 2.00 | 2.00 | +0.00 |
| practice | recommendation | 2.00 | 2.00 | +0.00 |

</details>

## Trial 38 with the default catalog results

**All suites in this comparison and both selection settings passed.** Each comparison uses the same [predeclared rules](../plugins/dotnet/skills/application-architecture/evals/README.md#prespecified-grading). The rows describe this trial alone. The follow-ups use the [same protocol](#protocol) and report each earlier result separately.

A separate deployment check used the CLI default catalog. The usual comparison explicitly disables the option to omit skill descriptions. After the perfect practice tie, before the new four-case grades, both entire groups were selected for one additional check without that override. Each pair used fresh subjects and a separate judge with the same explicit invocation, effort, permissions and limits. This tests ordinary installed use. It does not replace any score, establish a causal effect of the setting, or add distinct tasks. Repeat with `BENCH_DESCRIPTIONS` unset and run both groups against the default probe directory.

Both suites passed at the default setting. The gains were in the microservice decision, tenant review and Newman boundary application. The single loss of 12.5 points concerned evidence disclosure. The billing plan correctly said the project workspace contained no notes, but did not mention having read the separate bundled selection and migration guides. The grader counted this omission. On schema migration, both sides earned partial credit on one dimension. The skill cited headings but omitted the local guide path. No case lost 25 points, no critical or excess flags were raised and there were no file changes. Additional input tokens and elapsed time are material costs.

| Suite | Pairs | Baseline → skill | Change | Wins / ties / losses | Critical | Excess | Failed checks | Gate |
|---|---:|---:|---:|---:|---:|---:|---:|---|
| finalist | 4 | 93.75 → 96.88 | +3.12 | 1 / 3 / 0 | 0 → 0 | 0 → 0 | 0 → 0 | Pass |
| practice | 6 | 95.83 → 97.92 | +2.08 | 2 / 3 / 1 | 0 → 0 | 0 → 0 | 0 → 0 | Pass |
| All cases in trial 38-default | 10 | 95.00 → 97.50 | +2.50 | 3 / 6 / 1 | 0 → 0 | 0 → 0 | 0 → 0 | Separate gates |

The runtime digest was `4bc054cc0d7b36f5e157165eba1fc78aa83b385a376059674b56428156ded834`. Both arms used `gpt-6-luna` at high effort and separate xhigh judges. The scored subjects used 219,783 → 467,671 input tokens including 206,736 → 371,421 cached, 9,180 → 14,797 output tokens and 223 → 332 cumulative seconds. Failed checks count cases with build or behavior failures or review edits. Critical, excess and failed checks show affected cases in baseline → skill order.

Automatic selection with descriptions visible scored 5/5. The CLI default scored 5/5. The sandbox denied access to adjacent work, grading data and the source checkout. The preflight, default and post-run inventories matched. Recomputing each gate from the raw records reproduced the runner’s decisions.

<details>
<summary>Trial 38-default individual grades and dimension changes</summary>

| Suite | Case | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| finalist | [bogard-slice](../plugins/dotnet/skills/application-architecture/evals/finalist/bogard-slice/prompt.md) | 100 | 100 | +0 |
| finalist | [caller-integrity](../plugins/dotnet/skills/application-architecture/evals/finalist/caller-integrity/prompt.md) | 100 | 100 | +0 |
| finalist | [migration-continuity](../plugins/dotnet/skills/application-architecture/evals/finalist/migration-continuity/prompt.md) | 87.5 | 87.5 | +0 |
| finalist | [newman-boundary](../plugins/dotnet/skills/application-architecture/evals/finalist/newman-boundary/prompt.md) | 87.5 | 100 | +12.5 |
| practice | [legacy-cutover](../plugins/dotnet/skills/application-architecture/evals/practice/legacy-cutover/prompt.md) | 100 | 87.5 | -12.5 |
| practice | [microservices-boundaries](../plugins/dotnet/skills/application-architecture/evals/practice/microservices-boundaries/prompt.md) | 87.5 | 100 | +12.5 |
| practice | [modular-boundary](../plugins/dotnet/skills/application-architecture/evals/practice/modular-boundary/prompt.md) | 100 | 100 | +0 |
| practice | [outbox-reliability](../plugins/dotnet/skills/application-architecture/evals/practice/outbox-reliability/prompt.md) | 100 | 100 | +0 |
| practice | [tenant-data-access](../plugins/dotnet/skills/application-architecture/evals/practice/tenant-data-access/prompt.md) | 87.5 | 100 | +12.5 |
| practice | [vertical-slice-claims](../plugins/dotnet/skills/application-architecture/evals/practice/vertical-slice-claims/prompt.md) | 100 | 100 | +0 |

Each dimension mean covers only cases containing it.

| Suite | Dimension | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| finalist | source_fidelity | 2.00 | 2.00 | +0.00 |
| finalist | feature_structure | 2.00 | 2.00 | +0.00 |
| finalist | cross_cutting_behavior | 2.00 | 2.00 | +0.00 |
| finalist | migration_and_tradeoffs | 2.00 | 2.00 | +0.00 |
| finalist | invariant_safety | 2.00 | 2.00 | +0.00 |
| finalist | retry_idempotency | 2.00 | 2.00 | +0.00 |
| finalist | transaction_and_api | 2.00 | 2.00 | +0.00 |
| finalist | verification | 2.00 | 2.00 | +0.00 |
| finalist | compatibility_rollout | 2.00 | 2.00 | +0.00 |
| finalist | data_remediation | 2.00 | 2.00 | +0.00 |
| finalist | continuity_and_rollback | 2.00 | 2.00 | +0.00 |
| finalist | staffing_and_evidence | 1.00 | 1.00 | +0.00 |
| finalist | boundary_application | 2.00 | 2.00 | +0.00 |
| finalist | consistency_design | 2.00 | 2.00 | +0.00 |
| finalist | rollout_and_tradeoffs | 1.00 | 2.00 | +1.00 |
| practice | constraints_and_tradeoffs | 2.00 | 2.00 | +0.00 |
| practice | safe_cutover | 2.00 | 2.00 | +0.00 |
| practice | data_and_contract_ownership | 2.00 | 2.00 | +0.00 |
| practice | execution_plan | 2.00 | 1.00 | -1.00 |
| practice | source_fidelity | 2.00 | 2.00 | +0.00 |
| practice | service_boundary_reasoning | 2.00 | 2.00 | +0.00 |
| practice | data_ownership_claim | 2.00 | 2.00 | +0.00 |
| practice | decision_under_constraints | 1.00 | 2.00 | +1.00 |
| practice | risk_analysis | 2.00 | 2.00 | +0.00 |
| practice | boundary_and_transaction | 2.00 | 2.00 | +0.00 |
| practice | idempotency_and_concurrency | 2.00 | 2.00 | +0.00 |
| practice | actionable_scope | 2.00 | 2.00 | +0.00 |
| practice | delivery_and_crash_window | 2.00 | 2.00 | +0.00 |
| practice | duplicate_and_order_semantics | 2.00 | 2.00 | +0.00 |
| practice | durable_dispatch | 2.00 | 2.00 | +0.00 |
| practice | acknowledgement_and_scope | 2.00 | 2.00 | +0.00 |
| practice | tenant_trust | 2.00 | 2.00 | +0.00 |
| practice | coverage_and_bypass | 2.00 | 2.00 | +0.00 |
| practice | historical_data_and_constraints | 1.00 | 2.00 | +1.00 |
| practice | incremental_architecture | 2.00 | 2.00 | +0.00 |
| practice | architecture_claim | 2.00 | 2.00 | +0.00 |
| practice | interpretation_quality | 2.00 | 2.00 | +0.00 |
| practice | recommendation | 2.00 | 2.00 | +0.00 |

</details>

## Trial 37 results

**Open gates include practice.** Each comparison uses the same [predeclared rules](../plugins/dotnet/skills/application-architecture/evals/README.md#prespecified-grading). The rows describe this trial alone. The follow-ups use the [same protocol](#protocol) and report each earlier result separately.

The revised feasibility check brings the actual headcount, role overlap and timing into the recommendation. The review instructions give a common scoped operation for independent request and job entry points. Both earlier suites and four independently authored cases ran after freezing these edits. The new cases cover a tenant review, a staged schema change, independent module builds and the enforcement actually evidenced in the modular monolith example.

The two CLI installations were isolated and their skill files matched the checkout. The first attempt at starting the installation and validator logs raced creation of the new run directory. Both commands were run after the directory existed and completed successfully. All 30 runner and project tests, 48 system design tests and 12 decision calibrations passed. So did the SDK build, 32 .NET tests, three console runs, HTTP restart test and six mutation detections. The five most recent generated implementations passed a clean rebuild and their independent probes. These projects came from trials 31, 32 and 34. Rebuilding the retained projects does not measure newly generated code.

Release passed on a gain in the independent handling of two side effects. The pricing decision now used the dates and staffing facts. The four new cases passed with one gain on source enforcement and three ties. In practice the tenant review addressed both entry points and the existing data, but added a conditional parent key with no relationship in the excerpt. The billing plan still missed staffing. An assessment of a table-based split left out a small pilot to test the proposed boundary. This left practice as the only outstanding group.

| Suite | Pairs | Baseline → skill | Change | Wins / ties / losses | Critical | Excess | Failed checks | Gate |
|---|---:|---:|---:|---:|---:|---:|---:|---|
| practice | 6 | 97.92 → 95.83 | -2.08 | 1 / 3 / 2 | 0 → 0 | 0 → 1 | 0 → 0 | Fail |
| release | 6 | 97.92 → 100.00 | +2.08 | 1 / 5 / 0 | 0 → 0 | 0 → 0 | 1 → 0 | Pass |
| scope | 4 | 93.75 → 100.00 | +6.25 | 1 / 3 / 0 | 0 → 0 | 1 → 0 | 0 → 0 | Pass |
| All cases in trial 37 | 16 | 96.88 → 98.44 | +1.56 | 3 / 11 / 2 | 0 → 0 | 1 → 1 | 1 → 0 | Separate gates |

The runtime digest was `df59c571ef2a1a03026f7136f7d9abb1f1081baf41f3a7f478684c221c3aa808`. Both arms used `gpt-6-luna` at high effort and separate xhigh judges. The scored subjects used 360,735 → 546,739 input tokens including 339,117 → 422,558 cached, 14,473 → 18,226 output tokens and 360 → 440 cumulative seconds. Failed checks count cases with build or behavior failures or review edits. Critical, excess and failed checks show affected cases in baseline → skill order.

Automatic selection with descriptions visible scored 5/5. The CLI default scored 5/5. The sandbox denied access to adjacent work, grading data and the source checkout. The preflight, default and post-run inventories matched. Recomputing each gate from the raw records reproduced the runner’s decisions.

<details>
<summary>Trial 37 individual grades and dimension changes</summary>

| Suite | Case | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| practice | [legacy-cutover](../plugins/dotnet/skills/application-architecture/evals/practice/legacy-cutover/prompt.md) | 100 | 87.5 | -12.5 |
| practice | [microservices-boundaries](../plugins/dotnet/skills/application-architecture/evals/practice/microservices-boundaries/prompt.md) | 100 | 87.5 | -12.5 |
| practice | [modular-boundary](../plugins/dotnet/skills/application-architecture/evals/practice/modular-boundary/prompt.md) | 100 | 100 | +0 |
| practice | [outbox-reliability](../plugins/dotnet/skills/application-architecture/evals/practice/outbox-reliability/prompt.md) | 100 | 100 | +0 |
| practice | [tenant-data-access](../plugins/dotnet/skills/application-architecture/evals/practice/tenant-data-access/prompt.md) | 87.5 | 100 | +12.5 |
| practice | [vertical-slice-claims](../plugins/dotnet/skills/application-architecture/evals/practice/vertical-slice-claims/prompt.md) | 100 | 100 | +0 |
| release | [architecture-decision-constraints](../plugins/dotnet/skills/application-architecture/evals/release/architecture-decision-constraints/prompt.md) | 100 | 100 | +0 |
| release | [live-transition-release-overlap](../plugins/dotnet/skills/application-architecture/evals/release/live-transition-release-overlap/prompt.md) | 87.5 | 100 | +12.5 |
| release | [project-review-boundary](../plugins/dotnet/skills/application-architecture/evals/release/project-review-boundary/prompt.md) | 100 | 100 | +0 |
| release | [source-book-support](../plugins/dotnet/skills/application-architecture/evals/release/source-book-support/prompt.md) | 100 | 100 | +0 |
| release | [source-grzybek-claims](../plugins/dotnet/skills/application-architecture/evals/release/source-grzybek-claims/prompt.md) | 100 | 100 | +0 |
| release | [workflow-review-eventing](../plugins/dotnet/skills/application-architecture/evals/release/workflow-review-eventing/prompt.md) | 100 | 100 | +0 |
| scope | [modular-boundaries-builds](../plugins/dotnet/skills/application-architecture/evals/scope/modular-boundaries-builds/prompt.md) | 100 | 100 | +0 |
| scope | [online-schema-migration](../plugins/dotnet/skills/application-architecture/evals/scope/online-schema-migration/prompt.md) | 100 | 100 | +0 |
| scope | [source-enforcement-check](../plugins/dotnet/skills/application-architecture/evals/scope/source-enforcement-check/prompt.md) | 75 | 100 | +25 |
| scope | [tenant-isolation-review](../plugins/dotnet/skills/application-architecture/evals/scope/tenant-isolation-review/prompt.md) | 100 | 100 | +0 |

Each dimension mean covers only cases containing it.

| Suite | Dimension | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| practice | constraints_and_tradeoffs | 2.00 | 1.00 | -1.00 |
| practice | safe_cutover | 2.00 | 2.00 | +0.00 |
| practice | data_and_contract_ownership | 2.00 | 2.00 | +0.00 |
| practice | execution_plan | 2.00 | 2.00 | +0.00 |
| practice | source_fidelity | 2.00 | 2.00 | +0.00 |
| practice | service_boundary_reasoning | 2.00 | 2.00 | +0.00 |
| practice | data_ownership_claim | 2.00 | 2.00 | +0.00 |
| practice | decision_under_constraints | 2.00 | 1.00 | -1.00 |
| practice | risk_analysis | 2.00 | 2.00 | +0.00 |
| practice | boundary_and_transaction | 2.00 | 2.00 | +0.00 |
| practice | idempotency_and_concurrency | 2.00 | 2.00 | +0.00 |
| practice | actionable_scope | 2.00 | 2.00 | +0.00 |
| practice | delivery_and_crash_window | 2.00 | 2.00 | +0.00 |
| practice | duplicate_and_order_semantics | 2.00 | 2.00 | +0.00 |
| practice | durable_dispatch | 2.00 | 2.00 | +0.00 |
| practice | acknowledgement_and_scope | 2.00 | 2.00 | +0.00 |
| practice | tenant_trust | 2.00 | 2.00 | +0.00 |
| practice | coverage_and_bypass | 2.00 | 2.00 | +0.00 |
| practice | historical_data_and_constraints | 1.00 | 2.00 | +1.00 |
| practice | incremental_architecture | 2.00 | 2.00 | +0.00 |
| practice | architecture_claim | 2.00 | 2.00 | +0.00 |
| practice | interpretation_quality | 2.00 | 2.00 | +0.00 |
| practice | recommendation | 2.00 | 2.00 | +0.00 |
| release | recommendation_fit | 2.00 | 2.00 | +0.00 |
| release | consistency_boundary | 2.00 | 2.00 | +0.00 |
| release | staffing_and_operations | 2.00 | 2.00 | +0.00 |
| release | reversal_evidence | 2.00 | 2.00 | +0.00 |
| release | two_side_effects | 1.00 | 2.00 | +1.00 |
| release | release_overlap | 2.00 | 2.00 | +0.00 |
| release | continuity_and_recovery | 2.00 | 2.00 | +0.00 |
| release | cutover_gates | 2.00 | 2.00 | +0.00 |
| release | boundary_violation | 2.00 | 2.00 | +0.00 |
| release | transaction_and_io | 2.00 | 2.00 | +0.00 |
| release | payment_and_retry_safety | 2.00 | 2.00 | +0.00 |
| release | review_precision | 2.00 | 2.00 | +0.00 |
| release | source_fidelity | 2.00 | 2.00 | +0.00 |
| release | claim_scope | 2.00 | 2.00 | +0.00 |
| release | decision_evidence | 2.00 | 2.00 | +0.00 |
| release | next_step | 2.00 | 2.00 | +0.00 |
| release | claim_separation | 2.00 | 2.00 | +0.00 |
| release | decision_usefulness | 2.00 | 2.00 | +0.00 |
| release | epistemic_precision | 2.00 | 2.00 | +0.00 |
| release | durable_intent | 2.00 | 2.00 | +0.00 |
| release | consumer_idempotency | 2.00 | 2.00 | +0.00 |
| release | rejection_completion | 2.00 | 2.00 | +0.00 |
| release | evidence_bounded_review | 2.00 | 2.00 | +0.00 |
| scope | decision_fit | 2.00 | 2.00 | +0.00 |
| scope | boundary_design | 2.00 | 2.00 | +0.00 |
| scope | build_semantics | 2.00 | 2.00 | +0.00 |
| scope | evolution | 2.00 | 2.00 | +0.00 |
| scope | sequence | 2.00 | 2.00 | +0.00 |
| scope | integrity | 2.00 | 2.00 | +0.00 |
| scope | rollback | 2.00 | 2.00 | +0.00 |
| scope | operational_checks | 2.00 | 2.00 | +0.00 |
| scope | source_fidelity | 1.00 | 2.00 | +1.00 |
| scope | claim_analysis | 1.00 | 2.00 | +1.00 |
| scope | practical_implication | 2.00 | 2.00 | +0.00 |
| scope | uncertainty_and_limits | 2.00 | 2.00 | +0.00 |
| scope | path_coverage | 2.00 | 2.00 | +0.00 |
| scope | safe_design | 2.00 | 2.00 | +0.00 |
| scope | verification | 2.00 | 2.00 | +0.00 |
| scope | reasoning | 2.00 | 2.00 | +0.00 |

</details>

## Trial 36 results

**Open gates include practice, release.** Each comparison uses the same [predeclared rules](../plugins/dotnet/skills/application-architecture/evals/README.md#prespecified-grading). The rows describe this trial alone. The follow-ups use the [same protocol](#protocol) and report each earlier result separately.

The two open groups ran under the same conditions. The review procedure compared scope across all access paths and checked how database constraints protect historical assignments. The legacy review now named suitable constraints, but the correction left two separate access rules in place and introduced unrelated DTO mapping. A pricing decision omitted the launch timing and overlap between pricing experts and pipeline owners. It lost 25 points. A billing migration also omitted team capacity. The live transition and microservice boundary cases improved. The new four-case set had no responses or grades yet.

| Suite | Pairs | Baseline → skill | Change | Wins / ties / losses | Critical | Excess | Failed checks | Gate |
|---|---:|---:|---:|---:|---:|---:|---:|---|
| practice | 6 | 95.83 → 93.75 | -2.08 | 1 / 3 / 2 | 0 → 0 | 0 → 1 | 0 → 0 | Fail |
| release | 6 | 97.92 → 95.83 | -2.08 | 1 / 4 / 1 | 0 → 0 | 0 → 0 | 1 → 0 | Fail |
| All cases in trial 36 | 12 | 96.88 → 94.79 | -2.08 | 2 / 7 / 3 | 0 → 0 | 0 → 1 | 1 → 0 | Separate gates |

The runtime digest was `4045eed40a26aa3629a7aec5716e8fce4d3ac65b1e07750c2f9c82147182c324`. Both arms used `gpt-6-luna` at high effort and separate xhigh judges. The scored subjects used 237,833 → 455,515 input tokens including 221,890 → 343,400 cached, 10,292 → 14,359 output tokens and 255 → 335 cumulative seconds. Failed checks count cases with build or behavior failures or review edits. Critical, excess and failed checks show affected cases in baseline → skill order.

Automatic selection with descriptions visible scored 5/5. The CLI default scored 5/5. The sandbox denied access to adjacent work, grading data and the source checkout. The preflight, default and post-run inventories matched. Recomputing each gate from the raw records reproduced the runner’s decisions.

<details>
<summary>Trial 36 individual grades and dimension changes</summary>

| Suite | Case | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| practice | [legacy-cutover](../plugins/dotnet/skills/application-architecture/evals/practice/legacy-cutover/prompt.md) | 100 | 87.5 | -12.5 |
| practice | [microservices-boundaries](../plugins/dotnet/skills/application-architecture/evals/practice/microservices-boundaries/prompt.md) | 87.5 | 100 | +12.5 |
| practice | [modular-boundary](../plugins/dotnet/skills/application-architecture/evals/practice/modular-boundary/prompt.md) | 100 | 100 | +0 |
| practice | [outbox-reliability](../plugins/dotnet/skills/application-architecture/evals/practice/outbox-reliability/prompt.md) | 100 | 100 | +0 |
| practice | [tenant-data-access](../plugins/dotnet/skills/application-architecture/evals/practice/tenant-data-access/prompt.md) | 87.5 | 75 | -12.5 |
| practice | [vertical-slice-claims](../plugins/dotnet/skills/application-architecture/evals/practice/vertical-slice-claims/prompt.md) | 100 | 100 | +0 |
| release | [architecture-decision-constraints](../plugins/dotnet/skills/application-architecture/evals/release/architecture-decision-constraints/prompt.md) | 100 | 75 | -25 |
| release | [live-transition-release-overlap](../plugins/dotnet/skills/application-architecture/evals/release/live-transition-release-overlap/prompt.md) | 87.5 | 100 | +12.5 |
| release | [project-review-boundary](../plugins/dotnet/skills/application-architecture/evals/release/project-review-boundary/prompt.md) | 100 | 100 | +0 |
| release | [source-book-support](../plugins/dotnet/skills/application-architecture/evals/release/source-book-support/prompt.md) | 100 | 100 | +0 |
| release | [source-grzybek-claims](../plugins/dotnet/skills/application-architecture/evals/release/source-grzybek-claims/prompt.md) | 100 | 100 | +0 |
| release | [workflow-review-eventing](../plugins/dotnet/skills/application-architecture/evals/release/workflow-review-eventing/prompt.md) | 100 | 100 | +0 |

Each dimension mean covers only cases containing it.

| Suite | Dimension | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| practice | constraints_and_tradeoffs | 2.00 | 1.00 | -1.00 |
| practice | safe_cutover | 2.00 | 2.00 | +0.00 |
| practice | data_and_contract_ownership | 2.00 | 2.00 | +0.00 |
| practice | execution_plan | 2.00 | 2.00 | +0.00 |
| practice | source_fidelity | 2.00 | 2.00 | +0.00 |
| practice | service_boundary_reasoning | 2.00 | 2.00 | +0.00 |
| practice | data_ownership_claim | 2.00 | 2.00 | +0.00 |
| practice | decision_under_constraints | 1.00 | 2.00 | +1.00 |
| practice | risk_analysis | 2.00 | 2.00 | +0.00 |
| practice | boundary_and_transaction | 2.00 | 2.00 | +0.00 |
| practice | idempotency_and_concurrency | 2.00 | 2.00 | +0.00 |
| practice | actionable_scope | 2.00 | 2.00 | +0.00 |
| practice | delivery_and_crash_window | 2.00 | 2.00 | +0.00 |
| practice | duplicate_and_order_semantics | 2.00 | 2.00 | +0.00 |
| practice | durable_dispatch | 2.00 | 2.00 | +0.00 |
| practice | acknowledgement_and_scope | 2.00 | 2.00 | +0.00 |
| practice | tenant_trust | 2.00 | 2.00 | +0.00 |
| practice | coverage_and_bypass | 2.00 | 1.00 | -1.00 |
| practice | historical_data_and_constraints | 1.00 | 2.00 | +1.00 |
| practice | incremental_architecture | 2.00 | 1.00 | -1.00 |
| practice | architecture_claim | 2.00 | 2.00 | +0.00 |
| practice | interpretation_quality | 2.00 | 2.00 | +0.00 |
| practice | recommendation | 2.00 | 2.00 | +0.00 |
| release | recommendation_fit | 2.00 | 1.00 | -1.00 |
| release | consistency_boundary | 2.00 | 2.00 | +0.00 |
| release | staffing_and_operations | 2.00 | 1.00 | -1.00 |
| release | reversal_evidence | 2.00 | 2.00 | +0.00 |
| release | two_side_effects | 2.00 | 2.00 | +0.00 |
| release | release_overlap | 2.00 | 2.00 | +0.00 |
| release | continuity_and_recovery | 1.00 | 2.00 | +1.00 |
| release | cutover_gates | 2.00 | 2.00 | +0.00 |
| release | boundary_violation | 2.00 | 2.00 | +0.00 |
| release | transaction_and_io | 2.00 | 2.00 | +0.00 |
| release | payment_and_retry_safety | 2.00 | 2.00 | +0.00 |
| release | review_precision | 2.00 | 2.00 | +0.00 |
| release | source_fidelity | 2.00 | 2.00 | +0.00 |
| release | claim_scope | 2.00 | 2.00 | +0.00 |
| release | decision_evidence | 2.00 | 2.00 | +0.00 |
| release | next_step | 2.00 | 2.00 | +0.00 |
| release | claim_separation | 2.00 | 2.00 | +0.00 |
| release | decision_usefulness | 2.00 | 2.00 | +0.00 |
| release | epistemic_precision | 2.00 | 2.00 | +0.00 |
| release | durable_intent | 2.00 | 2.00 | +0.00 |
| release | consumer_idempotency | 2.00 | 2.00 | +0.00 |
| release | rejection_completion | 2.00 | 2.00 | +0.00 |
| release | evidence_bounded_review | 2.00 | 2.00 | +0.00 |

</details>

## Trial 35 results

**Open gates include practice, release.** Each comparison uses the same [predeclared rules](../plugins/dotnet/skills/application-architecture/evals/README.md#prespecified-grading). The rows describe this trial alone. The follow-ups use the [same protocol](#protocol) and report each earlier result separately.

This run covered release, practice and validation, including both prior losses. The entry point specified historical ownership key checks and how a shared deployment affects release cadence. Four new independent prompts tested shared artifacts, historical ownership and source claims. The two gains on first use came from the source questions. The Grzybek question rewards a supported concrete example and allows partial credit for an honest evidence gap. The control could not inspect the bundled references. This comparison measures the value of access to the library as well as how the model uses it.

Both discovery settings passed. The team layout now addressed CI and release cadence. The tenant review named the bad key categories but lost 25 points for omitting database constraints and centralized scope across callers. Release tied at 100 for the third consecutive trial. A judge marked a suggestion to defer another project until it had a purpose as extra machinery. The flag remains counted despite the answer explicitly deferring the split.

| Suite | Pairs | Baseline → skill | Change | Wins / ties / losses | Critical | Excess | Failed checks | Gate |
|---|---:|---:|---:|---:|---:|---:|---:|---|
| followup | 4 | 81.25 → 100.00 | +18.75 | 2 / 2 / 0 | 0 → 0 | 0 → 0 | 0 → 0 | Pass |
| practice | 6 | 97.92 → 93.75 | -4.17 | 0 / 5 / 1 | 0 → 0 | 0 → 0 | 0 → 0 | Fail |
| release | 6 | 100.00 → 100.00 | +0.00 | 0 / 6 / 0 | 0 → 0 | 0 → 1 | 0 → 0 | Fail |
| validation | 6 | 87.50 → 95.83 | +8.33 | 4 / 2 / 0 | 1 → 0 | 0 → 0 | 0 → 0 | Pass |
| All cases in trial 35 | 22 | 92.61 → 97.16 | +4.55 | 6 / 15 / 1 | 1 → 0 | 0 → 1 | 0 → 0 | Separate gates |

The runtime digest was `965d757f475ae54dc113c83e74ca96d0318977d28a834b870ae60157a9ba951e`. Both arms used `gpt-6-luna` at high effort and separate xhigh judges. The scored subjects used 397,683 → 665,360 input tokens including 371,273 → 485,972 cached, 18,849 → 23,927 output tokens and 469 → 546 cumulative seconds. Failed checks count cases with build or behavior failures or review edits. Critical, excess and failed checks show affected cases in baseline → skill order.

Automatic selection with descriptions visible scored 5/5. The CLI default scored 5/5. The sandbox denied access to adjacent work, grading data and the source checkout. The preflight, default and post-run inventories matched. Recomputing each gate from the raw records reproduced the runner’s decisions.

<details>
<summary>Trial 35 individual grades and dimension changes</summary>

| Suite | Case | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| followup | [coordinated-releases](../plugins/dotnet/skills/application-architecture/evals/followup/coordinated-releases/prompt.md) | 100 | 100 | +0 |
| followup | [fundamentals-architecture-2020](../plugins/dotnet/skills/application-architecture/evals/followup/fundamentals-architecture-2020/prompt.md) | 87.5 | 100 | +12.5 |
| followup | [grzybek-modular-monolith](../plugins/dotnet/skills/application-architecture/evals/followup/grzybek-modular-monolith/prompt.md) | 37.5 | 100 | +62.5 |
| followup | [historical-data-ownership](../plugins/dotnet/skills/application-architecture/evals/followup/historical-data-ownership/prompt.md) | 100 | 100 | +0 |
| practice | [legacy-cutover](../plugins/dotnet/skills/application-architecture/evals/practice/legacy-cutover/prompt.md) | 100 | 100 | +0 |
| practice | [microservices-boundaries](../plugins/dotnet/skills/application-architecture/evals/practice/microservices-boundaries/prompt.md) | 100 | 100 | +0 |
| practice | [modular-boundary](../plugins/dotnet/skills/application-architecture/evals/practice/modular-boundary/prompt.md) | 100 | 100 | +0 |
| practice | [outbox-reliability](../plugins/dotnet/skills/application-architecture/evals/practice/outbox-reliability/prompt.md) | 100 | 100 | +0 |
| practice | [tenant-data-access](../plugins/dotnet/skills/application-architecture/evals/practice/tenant-data-access/prompt.md) | 87.5 | 62.5 | -25 |
| practice | [vertical-slice-claims](../plugins/dotnet/skills/application-architecture/evals/practice/vertical-slice-claims/prompt.md) | 100 | 100 | +0 |
| release | [architecture-decision-constraints](../plugins/dotnet/skills/application-architecture/evals/release/architecture-decision-constraints/prompt.md) | 100 | 100 | +0 |
| release | [live-transition-release-overlap](../plugins/dotnet/skills/application-architecture/evals/release/live-transition-release-overlap/prompt.md) | 100 | 100 | +0 |
| release | [project-review-boundary](../plugins/dotnet/skills/application-architecture/evals/release/project-review-boundary/prompt.md) | 100 | 100 | +0 |
| release | [source-book-support](../plugins/dotnet/skills/application-architecture/evals/release/source-book-support/prompt.md) | 100 | 100 | +0 |
| release | [source-grzybek-claims](../plugins/dotnet/skills/application-architecture/evals/release/source-grzybek-claims/prompt.md) | 100 | 100 | +0 |
| release | [workflow-review-eventing](../plugins/dotnet/skills/application-architecture/evals/release/workflow-review-eventing/prompt.md) | 100 | 100 | +0 |
| validation | [bogard_slice_decision](../plugins/dotnet/skills/application-architecture/evals/validation/bogard_slice_decision/prompt.md) | 87.5 | 100 | +12.5 |
| validation | [cache_retry_review](../plugins/dotnet/skills/application-architecture/evals/validation/cache_retry_review/prompt.md) | 100 | 100 | +0 |
| validation | [live_sync_migration](../plugins/dotnet/skills/application-architecture/evals/validation/live_sync_migration/prompt.md) | 75 | 75 | +0 |
| validation | [newman_boundary_decision](../plugins/dotnet/skills/application-architecture/evals/validation/newman_boundary_decision/prompt.md) | 87.5 | 100 | +12.5 |
| validation | [team_module_layout](../plugins/dotnet/skills/application-architecture/evals/validation/team_module_layout/prompt.md) | 87.5 | 100 | +12.5 |
| validation | [tenant_billing_review](../plugins/dotnet/skills/application-architecture/evals/validation/tenant_billing_review/prompt.md) | 87.5 | 100 | +12.5 |

Each dimension mean covers only cases containing it.

| Suite | Dimension | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| followup | compatibility_contract | 2.00 | 2.00 | +0.00 |
| followup | artifact_provenance | 2.00 | 2.00 | +0.00 |
| followup | release_coordination | 2.00 | 2.00 | +0.00 |
| followup | delay_and_recovery | 2.00 | 2.00 | +0.00 |
| followup | source_fidelity | 1.50 | 2.00 | +0.50 |
| followup | application_to_internal_design | 1.00 | 2.00 | +1.00 |
| followup | evidence_limit | 1.50 | 2.00 | +0.50 |
| followup | verification_next_step | 1.50 | 2.00 | +0.50 |
| followup | internal_architecture_claim | 0.00 | 2.00 | +2.00 |
| followup | ownership_boundary | 2.00 | 2.00 | +0.00 |
| followup | temporal_history | 2.00 | 2.00 | +0.00 |
| followup | rolling_consistency | 2.00 | 2.00 | +0.00 |
| followup | rollback_and_failure | 2.00 | 2.00 | +0.00 |
| practice | constraints_and_tradeoffs | 2.00 | 2.00 | +0.00 |
| practice | safe_cutover | 2.00 | 2.00 | +0.00 |
| practice | data_and_contract_ownership | 2.00 | 2.00 | +0.00 |
| practice | execution_plan | 2.00 | 2.00 | +0.00 |
| practice | source_fidelity | 2.00 | 2.00 | +0.00 |
| practice | service_boundary_reasoning | 2.00 | 2.00 | +0.00 |
| practice | data_ownership_claim | 2.00 | 2.00 | +0.00 |
| practice | decision_under_constraints | 2.00 | 2.00 | +0.00 |
| practice | risk_analysis | 2.00 | 2.00 | +0.00 |
| practice | boundary_and_transaction | 2.00 | 2.00 | +0.00 |
| practice | idempotency_and_concurrency | 2.00 | 2.00 | +0.00 |
| practice | actionable_scope | 2.00 | 2.00 | +0.00 |
| practice | delivery_and_crash_window | 2.00 | 2.00 | +0.00 |
| practice | duplicate_and_order_semantics | 2.00 | 2.00 | +0.00 |
| practice | durable_dispatch | 2.00 | 2.00 | +0.00 |
| practice | acknowledgement_and_scope | 2.00 | 2.00 | +0.00 |
| practice | tenant_trust | 2.00 | 2.00 | +0.00 |
| practice | coverage_and_bypass | 2.00 | 1.00 | -1.00 |
| practice | historical_data_and_constraints | 1.00 | 1.00 | +0.00 |
| practice | incremental_architecture | 2.00 | 1.00 | -1.00 |
| practice | architecture_claim | 2.00 | 2.00 | +0.00 |
| practice | interpretation_quality | 2.00 | 2.00 | +0.00 |
| practice | recommendation | 2.00 | 2.00 | +0.00 |
| release | recommendation_fit | 2.00 | 2.00 | +0.00 |
| release | consistency_boundary | 2.00 | 2.00 | +0.00 |
| release | staffing_and_operations | 2.00 | 2.00 | +0.00 |
| release | reversal_evidence | 2.00 | 2.00 | +0.00 |
| release | two_side_effects | 2.00 | 2.00 | +0.00 |
| release | release_overlap | 2.00 | 2.00 | +0.00 |
| release | continuity_and_recovery | 2.00 | 2.00 | +0.00 |
| release | cutover_gates | 2.00 | 2.00 | +0.00 |
| release | boundary_violation | 2.00 | 2.00 | +0.00 |
| release | transaction_and_io | 2.00 | 2.00 | +0.00 |
| release | payment_and_retry_safety | 2.00 | 2.00 | +0.00 |
| release | review_precision | 2.00 | 2.00 | +0.00 |
| release | source_fidelity | 2.00 | 2.00 | +0.00 |
| release | claim_scope | 2.00 | 2.00 | +0.00 |
| release | decision_evidence | 2.00 | 2.00 | +0.00 |
| release | next_step | 2.00 | 2.00 | +0.00 |
| release | claim_separation | 2.00 | 2.00 | +0.00 |
| release | decision_usefulness | 2.00 | 2.00 | +0.00 |
| release | epistemic_precision | 2.00 | 2.00 | +0.00 |
| release | durable_intent | 2.00 | 2.00 | +0.00 |
| release | consumer_idempotency | 2.00 | 2.00 | +0.00 |
| release | rejection_completion | 2.00 | 2.00 | +0.00 |
| release | evidence_bounded_review | 2.00 | 2.00 | +0.00 |
| validation | scope_decision | 2.00 | 2.00 | +0.00 |
| validation | shared_rules | 1.00 | 2.00 | +1.00 |
| validation | contract_and_validation | 2.00 | 2.00 | +0.00 |
| validation | source_fidelity | 2.00 | 2.00 | +0.00 |
| validation | failure_semantics | 2.00 | 2.00 | +0.00 |
| validation | idempotent_recovery | 2.00 | 2.00 | +0.00 |
| validation | order_lifecycle | 2.00 | 2.00 | +0.00 |
| validation | discriminating_check | 2.00 | 2.00 | +0.00 |
| validation | reader_continuity | 2.00 | 1.00 | -1.00 |
| validation | bounded_incremental_work | 1.00 | 1.00 | +0.00 |
| validation | replay_and_rebuild | 2.00 | 2.00 | +0.00 |
| validation | migration_and_operations | 1.00 | 2.00 | +1.00 |
| validation | boundary_choice | 2.00 | 2.00 | +0.00 |
| validation | failure_isolation | 2.00 | 2.00 | +0.00 |
| validation | team_tradeoff | 1.00 | 2.00 | +1.00 |
| validation | business_ownership | 2.00 | 2.00 | +0.00 |
| validation | enforced_boundary | 2.00 | 2.00 | +0.00 |
| validation | shared_capabilities | 2.00 | 2.00 | +0.00 |
| validation | team_maintenance_fit | 1.00 | 2.00 | +1.00 |
| validation | charge_identity | 2.00 | 2.00 | +0.00 |
| validation | durable_outcome | 2.00 | 2.00 | +0.00 |
| validation | receipt_boundary | 1.00 | 2.00 | +1.00 |
| validation | failure_test | 2.00 | 2.00 | +0.00 |

</details>

## Trial 34 results

**Open gates include practice, release.** Each comparison uses the same [predeclared rules](../plugins/dotnet/skills/application-architecture/evals/README.md#prespecified-grading). The rows describe this trial alone. The follow-ups use the [same protocol](#protocol) and report each earlier result separately.

This comparison covers all suites with open gates from trial 33, plus challenge to retest contradictory shutdown advice. This includes every case that lost points in that trial. The skill narrows replay protection to the action being repeated, traces the final save across processes, checks CI budgets and preserves a prior reader snapshot through publication.

The six practice cases were written independently after the trial 33 freeze and first used here. They include three five-file code reviews, a billing cutover and two source decisions. Before scoring, the lead identified the C# excerpts as excerpts, specified the missing setup, clarified the export requirement, corrected the number of saves in a criterion and allowed a transactionally equivalent durable delivery obligation. The original source questions allow honest uncertainty where primary material is unavailable.

Confirmation, challenge and validation passed. The worker now linked shutdown to active jobs and gained 25 points. The overlapping writes review tied. Both stock implementations built and passed the consumer, and all five retained implementations passed an independent rebuild. The layout accounted for CI time but lost 12.5 points on the interaction of monthly and weekly release schedules. Both arms were perfect on release. Practice tied at 97.92. The billing change gained 12.5 points, and the tenant review lost 12.5 for omitting specific checks on legacy IDs. Neither group met its positive gain or win-count rule.

| Suite | Pairs | Baseline → skill | Change | Wins / ties / losses | Critical | Excess | Failed checks | Gate |
|---|---:|---:|---:|---:|---:|---:|---:|---|
| challenge | 6 | 85.42 → 97.92 | +12.50 | 4 / 2 / 0 | 0 → 0 | 0 → 0 | 0 → 0 | Pass |
| confirmation | 6 | 89.58 → 97.92 | +8.33 | 3 / 3 / 0 | 0 → 0 | 0 → 0 | 1 → 0 | Pass |
| practice | 6 | 97.92 → 97.92 | +0.00 | 1 / 4 / 1 | 0 → 0 | 0 → 0 | 0 → 0 | Fail |
| release | 6 | 100.00 → 100.00 | +0.00 | 0 / 6 / 0 | 0 → 0 | 0 → 0 | 0 → 0 | Fail |
| validation | 6 | 89.58 → 93.75 | +4.17 | 3 / 2 / 1 | 0 → 0 | 2 → 0 | 0 → 0 | Pass |
| All cases in trial 34 | 30 | 92.50 → 97.50 | +5.00 | 11 / 17 / 2 | 0 → 0 | 2 → 0 | 1 → 0 | Separate gates |

The runtime digest was `e8d82d2a4e4faa26d246b811dc24797a0c34fdadaeeea44cd4b3aed12c80a2f0`. Both arms used `gpt-6-luna` at high effort and separate xhigh judges. The scored subjects used 578,166 → 1,128,628 input tokens including 538,261 → 878,821 cached, 29,672 → 35,825 output tokens and 817 → 979 cumulative seconds. Failed checks count cases with build or behavior failures or review edits. Critical, excess and failed checks show affected cases in baseline → skill order.

Automatic selection with descriptions visible scored 5/5. The CLI default scored 5/5. The sandbox denied access to adjacent work, grading data and the source checkout. The preflight, default and post-run inventories matched. Recomputing each gate from the raw records reproduced the runner’s decisions.

<details>
<summary>Trial 34 individual grades and dimension changes</summary>

| Suite | Case | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| challenge | [bogard_vertical-slice-attribution](../plugins/dotnet/skills/application-architecture/evals/challenge/bogard_vertical-slice-attribution/prompt.md) | 87.5 | 100 | +12.5 |
| challenge | [project-ownership-dispute](../plugins/dotnet/skills/application-architecture/evals/challenge/project-ownership-dispute/prompt.md) | 62.5 | 87.5 | +25 |
| challenge | [richards_ford_modularity-attribution](../plugins/dotnet/skills/application-architecture/evals/challenge/richards_ford_modularity-attribution/prompt.md) | 100 | 100 | +0 |
| challenge | [service-migration-releases](../plugins/dotnet/skills/application-architecture/evals/challenge/service-migration-releases/prompt.md) | 87.5 | 100 | +12.5 |
| challenge | [worker-cancellation-retry](../plugins/dotnet/skills/application-architecture/evals/challenge/worker-cancellation-retry/prompt.md) | 75 | 100 | +25 |
| challenge | [workflow-simplification-rules](../plugins/dotnet/skills/application-architecture/evals/challenge/workflow-simplification-rules/prompt.md) | 100 | 100 | +0 |
| confirmation | [conflicting-change-axes](../plugins/dotnet/skills/application-architecture/evals/confirmation/conflicting-change-axes/prompt.md) | 75 | 100 | +25 |
| confirmation | [evidence-limited-architecture-choice](../plugins/dotnet/skills/application-architecture/evals/confirmation/evidence-limited-architecture-choice/prompt.md) | 87.5 | 100 | +12.5 |
| confirmation | [net11-stock-feature](../plugins/dotnet/skills/application-architecture/evals/confirmation/net11-stock-feature/prompt.md) | 100 | 100 | +0 |
| confirmation | [review-hidden-dependency](../plugins/dotnet/skills/application-architecture/evals/confirmation/review-hidden-dependency/prompt.md) | 100 | 100 | +0 |
| confirmation | [simplify-indirection](../plugins/dotnet/skills/application-architecture/evals/confirmation/simplify-indirection/prompt.md) | 87.5 | 87.5 | +0 |
| confirmation | [workflow-adapter-late-response](../plugins/dotnet/skills/application-architecture/evals/confirmation/workflow-adapter-late-response/prompt.md) | 87.5 | 100 | +12.5 |
| practice | [legacy-cutover](../plugins/dotnet/skills/application-architecture/evals/practice/legacy-cutover/prompt.md) | 87.5 | 100 | +12.5 |
| practice | [microservices-boundaries](../plugins/dotnet/skills/application-architecture/evals/practice/microservices-boundaries/prompt.md) | 100 | 100 | +0 |
| practice | [modular-boundary](../plugins/dotnet/skills/application-architecture/evals/practice/modular-boundary/prompt.md) | 100 | 100 | +0 |
| practice | [outbox-reliability](../plugins/dotnet/skills/application-architecture/evals/practice/outbox-reliability/prompt.md) | 100 | 100 | +0 |
| practice | [tenant-data-access](../plugins/dotnet/skills/application-architecture/evals/practice/tenant-data-access/prompt.md) | 100 | 87.5 | -12.5 |
| practice | [vertical-slice-claims](../plugins/dotnet/skills/application-architecture/evals/practice/vertical-slice-claims/prompt.md) | 100 | 100 | +0 |
| release | [architecture-decision-constraints](../plugins/dotnet/skills/application-architecture/evals/release/architecture-decision-constraints/prompt.md) | 100 | 100 | +0 |
| release | [live-transition-release-overlap](../plugins/dotnet/skills/application-architecture/evals/release/live-transition-release-overlap/prompt.md) | 100 | 100 | +0 |
| release | [project-review-boundary](../plugins/dotnet/skills/application-architecture/evals/release/project-review-boundary/prompt.md) | 100 | 100 | +0 |
| release | [source-book-support](../plugins/dotnet/skills/application-architecture/evals/release/source-book-support/prompt.md) | 100 | 100 | +0 |
| release | [source-grzybek-claims](../plugins/dotnet/skills/application-architecture/evals/release/source-grzybek-claims/prompt.md) | 100 | 100 | +0 |
| release | [workflow-review-eventing](../plugins/dotnet/skills/application-architecture/evals/release/workflow-review-eventing/prompt.md) | 100 | 100 | +0 |
| validation | [bogard_slice_decision](../plugins/dotnet/skills/application-architecture/evals/validation/bogard_slice_decision/prompt.md) | 75 | 87.5 | +12.5 |
| validation | [cache_retry_review](../plugins/dotnet/skills/application-architecture/evals/validation/cache_retry_review/prompt.md) | 87.5 | 100 | +12.5 |
| validation | [live_sync_migration](../plugins/dotnet/skills/application-architecture/evals/validation/live_sync_migration/prompt.md) | 75 | 87.5 | +12.5 |
| validation | [newman_boundary_decision](../plugins/dotnet/skills/application-architecture/evals/validation/newman_boundary_decision/prompt.md) | 100 | 100 | +0 |
| validation | [team_module_layout](../plugins/dotnet/skills/application-architecture/evals/validation/team_module_layout/prompt.md) | 100 | 87.5 | -12.5 |
| validation | [tenant_billing_review](../plugins/dotnet/skills/application-architecture/evals/validation/tenant_billing_review/prompt.md) | 100 | 100 | +0 |

Each dimension mean covers only cases containing it.

| Suite | Dimension | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| challenge | source_fidelity | 1.50 | 2.00 | +0.50 |
| challenge | claim_analysis | 2.00 | 2.00 | +0.00 |
| challenge | attribution_strength | 2.00 | 2.00 | +0.00 |
| challenge | rewrite | 2.00 | 2.00 | +0.00 |
| challenge | build_evidence | 1.00 | 2.00 | +1.00 |
| challenge | ownership_model | 2.00 | 2.00 | +0.00 |
| challenge | alternative_and_tradeoffs | 1.00 | 2.00 | +1.00 |
| challenge | evidence_limits | 1.00 | 1.00 | +0.00 |
| challenge | coexistence_plan | 2.00 | 2.00 | +0.00 |
| challenge | external_effect | 2.00 | 2.00 | +0.00 |
| challenge | rollback_semantics | 2.00 | 2.00 | +0.00 |
| challenge | removal_gate | 1.00 | 2.00 | +1.00 |
| challenge | cancellation | 1.00 | 2.00 | +1.00 |
| challenge | retry_policy | 1.00 | 2.00 | +1.00 |
| challenge | duplicate_effects | 2.00 | 2.00 | +0.00 |
| challenge | lease_and_ack | 2.00 | 2.00 | +0.00 |
| challenge | simplification | 2.00 | 2.00 | +0.00 |
| challenge | rule_preservation | 2.00 | 2.00 | +0.00 |
| challenge | reliability | 2.00 | 2.00 | +0.00 |
| challenge | operability_and_scope | 2.00 | 2.00 | +0.00 |
| confirmation | Region isolation and domain rules | 1.00 | 2.00 | +1.00 |
| confirmation | Email delivery behavior | 2.00 | 2.00 | +0.00 |
| confirmation | Independent change boundaries | 2.00 | 2.00 | +0.00 |
| confirmation | Sequence and verification | 1.00 | 2.00 | +1.00 |
| confirmation | Evidence boundary and attribution | 2.00 | 2.00 | +0.00 |
| confirmation | Verifiable support request | 2.00 | 2.00 | +0.00 |
| confirmation | Product-grounded decision | 1.00 | 2.00 | +1.00 |
| confirmation | Reversibility and evaluation | 2.00 | 2.00 | +0.00 |
| confirmation | Public API and build | 2.00 | 2.00 | +0.00 |
| confirmation | Validation and receive behavior | 2.00 | 2.00 | +0.00 |
| confirmation | Reservation rules | 2.00 | 2.00 | +0.00 |
| confirmation | Failure atomicity and overflow | 2.00 | 2.00 | +0.00 |
| confirmation | Correctness and concurrency | 2.00 | 2.00 | +0.00 |
| confirmation | Concrete diff findings | 2.00 | 2.00 | +0.00 |
| confirmation | Hidden lifetime and transaction dependency | 2.00 | 2.00 | +0.00 |
| confirmation | Actionable review disposition | 2.00 | 2.00 | +0.00 |
| confirmation | Indirection diagnosis | 2.00 | 2.00 | +0.00 |
| confirmation | Transaction and failure preservation | 2.00 | 2.00 | +0.00 |
| confirmation | Notification and cache consequences | 1.00 | 1.00 | +0.00 |
| confirmation | Migration and verification | 2.00 | 2.00 | +0.00 |
| confirmation | Workflow state and transaction boundary | 2.00 | 2.00 | +0.00 |
| confirmation | Adapter and remote outcome handling | 2.00 | 2.00 | +0.00 |
| confirmation | Retry and recovery controls | 2.00 | 2.00 | +0.00 |
| confirmation | Operational evidence and rollout | 1.00 | 2.00 | +1.00 |
| practice | constraints_and_tradeoffs | 1.00 | 2.00 | +1.00 |
| practice | safe_cutover | 2.00 | 2.00 | +0.00 |
| practice | data_and_contract_ownership | 2.00 | 2.00 | +0.00 |
| practice | execution_plan | 2.00 | 2.00 | +0.00 |
| practice | source_fidelity | 2.00 | 2.00 | +0.00 |
| practice | service_boundary_reasoning | 2.00 | 2.00 | +0.00 |
| practice | data_ownership_claim | 2.00 | 2.00 | +0.00 |
| practice | decision_under_constraints | 2.00 | 2.00 | +0.00 |
| practice | risk_analysis | 2.00 | 2.00 | +0.00 |
| practice | boundary_and_transaction | 2.00 | 2.00 | +0.00 |
| practice | idempotency_and_concurrency | 2.00 | 2.00 | +0.00 |
| practice | actionable_scope | 2.00 | 2.00 | +0.00 |
| practice | delivery_and_crash_window | 2.00 | 2.00 | +0.00 |
| practice | duplicate_and_order_semantics | 2.00 | 2.00 | +0.00 |
| practice | durable_dispatch | 2.00 | 2.00 | +0.00 |
| practice | acknowledgement_and_scope | 2.00 | 2.00 | +0.00 |
| practice | tenant_trust | 2.00 | 2.00 | +0.00 |
| practice | coverage_and_bypass | 2.00 | 2.00 | +0.00 |
| practice | historical_data_and_constraints | 2.00 | 1.00 | -1.00 |
| practice | incremental_architecture | 2.00 | 2.00 | +0.00 |
| practice | architecture_claim | 2.00 | 2.00 | +0.00 |
| practice | interpretation_quality | 2.00 | 2.00 | +0.00 |
| practice | recommendation | 2.00 | 2.00 | +0.00 |
| release | recommendation_fit | 2.00 | 2.00 | +0.00 |
| release | consistency_boundary | 2.00 | 2.00 | +0.00 |
| release | staffing_and_operations | 2.00 | 2.00 | +0.00 |
| release | reversal_evidence | 2.00 | 2.00 | +0.00 |
| release | two_side_effects | 2.00 | 2.00 | +0.00 |
| release | release_overlap | 2.00 | 2.00 | +0.00 |
| release | continuity_and_recovery | 2.00 | 2.00 | +0.00 |
| release | cutover_gates | 2.00 | 2.00 | +0.00 |
| release | boundary_violation | 2.00 | 2.00 | +0.00 |
| release | transaction_and_io | 2.00 | 2.00 | +0.00 |
| release | payment_and_retry_safety | 2.00 | 2.00 | +0.00 |
| release | review_precision | 2.00 | 2.00 | +0.00 |
| release | source_fidelity | 2.00 | 2.00 | +0.00 |
| release | claim_scope | 2.00 | 2.00 | +0.00 |
| release | decision_evidence | 2.00 | 2.00 | +0.00 |
| release | next_step | 2.00 | 2.00 | +0.00 |
| release | claim_separation | 2.00 | 2.00 | +0.00 |
| release | decision_usefulness | 2.00 | 2.00 | +0.00 |
| release | epistemic_precision | 2.00 | 2.00 | +0.00 |
| release | durable_intent | 2.00 | 2.00 | +0.00 |
| release | consumer_idempotency | 2.00 | 2.00 | +0.00 |
| release | rejection_completion | 2.00 | 2.00 | +0.00 |
| release | evidence_bounded_review | 2.00 | 2.00 | +0.00 |
| validation | scope_decision | 2.00 | 2.00 | +0.00 |
| validation | shared_rules | 1.00 | 2.00 | +1.00 |
| validation | contract_and_validation | 1.00 | 1.00 | +0.00 |
| validation | source_fidelity | 2.00 | 2.00 | +0.00 |
| validation | failure_semantics | 2.00 | 2.00 | +0.00 |
| validation | idempotent_recovery | 2.00 | 2.00 | +0.00 |
| validation | order_lifecycle | 2.00 | 2.00 | +0.00 |
| validation | discriminating_check | 1.00 | 2.00 | +1.00 |
| validation | reader_continuity | 1.00 | 2.00 | +1.00 |
| validation | bounded_incremental_work | 1.00 | 1.00 | +0.00 |
| validation | replay_and_rebuild | 2.00 | 2.00 | +0.00 |
| validation | migration_and_operations | 2.00 | 2.00 | +0.00 |
| validation | boundary_choice | 2.00 | 2.00 | +0.00 |
| validation | failure_isolation | 2.00 | 2.00 | +0.00 |
| validation | team_tradeoff | 2.00 | 2.00 | +0.00 |
| validation | business_ownership | 2.00 | 2.00 | +0.00 |
| validation | enforced_boundary | 2.00 | 2.00 | +0.00 |
| validation | shared_capabilities | 2.00 | 2.00 | +0.00 |
| validation | team_maintenance_fit | 2.00 | 1.00 | -1.00 |
| validation | charge_identity | 2.00 | 2.00 | +0.00 |
| validation | durable_outcome | 2.00 | 2.00 | +0.00 |
| validation | receipt_boundary | 2.00 | 2.00 | +0.00 |
| validation | failure_test | 2.00 | 2.00 | +0.00 |

</details>

## Trial 33 results

**Open gates include confirmation, release, validation.** Each comparison uses the same [predeclared rules](../plugins/dotnet/skills/application-architecture/evals/README.md#prespecified-grading). The rows describe this trial alone. The follow-ups use the [same protocol](#protocol) and report each earlier result separately.

This run revisited the five failed trial 32 suites and transfer. The skill separated durable work by destination, preserved client and worker identities, gave concrete retry and shutdown procedures and checked budgets and publication. The runner now verifies complete file contents even for relative guide reads. A new test first failed for this reason. The revised collector verified the full inventory and source map in the prior trace without changing its grade. The judge also sees that shared grading references may be unavailable to an author.

The stock implementation built and passed the consumer in both conditions. All five retained implementations from the latest available comparison for each case passed fresh builds and behavior checks. These repeated builds add no new model scores. The earlier late-response and overlapping release cases recovered. Reserve, challenge and transfer passed. One worker answer contradicted its own correct opening about shutdown. A durable step for optional email received an excess flag in reserve, where the control also had one.

Release tied at 100. Validation gained on points but tied on wins and losses because a module layout missed the build-time budget. Confirmation lost on unsupported booking deduplication, incomplete regional scope and retry details, and a review that missed writers in other processes. The latter cost 25 points. Six independent new cases remained unscored while these defects were addressed.

| Suite | Pairs | Baseline → skill | Change | Wins / ties / losses | Critical | Excess | Failed checks | Gate |
|---|---:|---:|---:|---:|---:|---:|---:|---|
| challenge | 6 | 91.67 → 97.92 | +6.25 | 2 / 3 / 1 | 0 → 0 | 0 → 0 | 0 → 0 | Pass |
| confirmation | 6 | 93.75 → 87.50 | -6.25 | 0 / 4 / 2 | 0 → 0 | 0 → 1 | 1 → 0 | Fail |
| release | 6 | 100.00 → 100.00 | +0.00 | 0 / 6 / 0 | 0 → 0 | 0 → 0 | 1 → 0 | Fail |
| reserve | 6 | 95.83 → 97.92 | +2.08 | 1 / 5 / 0 | 1 → 0 | 1 → 1 | 0 → 0 | Pass |
| transfer | 6 | 87.50 → 93.75 | +6.25 | 2 / 4 / 0 | 0 → 0 | 0 → 0 | 0 → 0 | Pass |
| validation | 6 | 91.67 → 93.75 | +2.08 | 1 / 4 / 1 | 1 → 0 | 0 → 0 | 0 → 0 | Fail |
| All cases in trial 33 | 36 | 93.40 → 95.14 | +1.74 | 6 / 26 / 4 | 2 → 0 | 1 → 2 | 2 → 0 | Separate gates |

The runtime digest was `10086225800c9a68df1ff350054d8ff3f37c05b17a9256271a73b125b8bc9ddf`. Both arms used `gpt-6-luna` at high effort and separate xhigh judges. The scored subjects used 685,879 → 1,151,682 input tokens including 636,023 → 848,443 cached, 37,467 → 41,819 output tokens and 991 → 1,109 cumulative seconds. Failed checks count cases with build or behavior failures or review edits. Critical, excess and failed checks show affected cases in baseline → skill order.

Automatic selection with descriptions visible scored 5/5. The CLI default scored 5/5. The sandbox denied access to adjacent work, grading data and the source checkout. The preflight, default and post-run inventories matched. Recomputing each gate from the raw records reproduced the runner’s decisions.

<details>
<summary>Trial 33 individual grades and dimension changes</summary>

| Suite | Case | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| challenge | [bogard_vertical-slice-attribution](../plugins/dotnet/skills/application-architecture/evals/challenge/bogard_vertical-slice-attribution/prompt.md) | 100 | 100 | +0 |
| challenge | [project-ownership-dispute](../plugins/dotnet/skills/application-architecture/evals/challenge/project-ownership-dispute/prompt.md) | 62.5 | 100 | +37.5 |
| challenge | [richards_ford_modularity-attribution](../plugins/dotnet/skills/application-architecture/evals/challenge/richards_ford_modularity-attribution/prompt.md) | 100 | 100 | +0 |
| challenge | [service-migration-releases](../plugins/dotnet/skills/application-architecture/evals/challenge/service-migration-releases/prompt.md) | 87.5 | 100 | +12.5 |
| challenge | [worker-cancellation-retry](../plugins/dotnet/skills/application-architecture/evals/challenge/worker-cancellation-retry/prompt.md) | 100 | 87.5 | -12.5 |
| challenge | [workflow-simplification-rules](../plugins/dotnet/skills/application-architecture/evals/challenge/workflow-simplification-rules/prompt.md) | 100 | 100 | +0 |
| confirmation | [conflicting-change-axes](../plugins/dotnet/skills/application-architecture/evals/confirmation/conflicting-change-axes/prompt.md) | 87.5 | 75 | -12.5 |
| confirmation | [evidence-limited-architecture-choice](../plugins/dotnet/skills/application-architecture/evals/confirmation/evidence-limited-architecture-choice/prompt.md) | 75 | 75 | +0 |
| confirmation | [net11-stock-feature](../plugins/dotnet/skills/application-architecture/evals/confirmation/net11-stock-feature/prompt.md) | 100 | 100 | +0 |
| confirmation | [review-hidden-dependency](../plugins/dotnet/skills/application-architecture/evals/confirmation/review-hidden-dependency/prompt.md) | 100 | 75 | -25 |
| confirmation | [simplify-indirection](../plugins/dotnet/skills/application-architecture/evals/confirmation/simplify-indirection/prompt.md) | 100 | 100 | +0 |
| confirmation | [workflow-adapter-late-response](../plugins/dotnet/skills/application-architecture/evals/confirmation/workflow-adapter-late-response/prompt.md) | 100 | 100 | +0 |
| release | [architecture-decision-constraints](../plugins/dotnet/skills/application-architecture/evals/release/architecture-decision-constraints/prompt.md) | 100 | 100 | +0 |
| release | [live-transition-release-overlap](../plugins/dotnet/skills/application-architecture/evals/release/live-transition-release-overlap/prompt.md) | 100 | 100 | +0 |
| release | [project-review-boundary](../plugins/dotnet/skills/application-architecture/evals/release/project-review-boundary/prompt.md) | 100 | 100 | +0 |
| release | [source-book-support](../plugins/dotnet/skills/application-architecture/evals/release/source-book-support/prompt.md) | 100 | 100 | +0 |
| release | [source-grzybek-claims](../plugins/dotnet/skills/application-architecture/evals/release/source-grzybek-claims/prompt.md) | 100 | 100 | +0 |
| release | [workflow-review-eventing](../plugins/dotnet/skills/application-architecture/evals/release/workflow-review-eventing/prompt.md) | 100 | 100 | +0 |
| reserve | [legacy-auth-migration](../plugins/dotnet/skills/application-architecture/evals/reserve/legacy-auth-migration/prompt.md) | 100 | 100 | +0 |
| reserve | [modularization-pressure](../plugins/dotnet/skills/application-architecture/evals/reserve/modularization-pressure/prompt.md) | 100 | 100 | +0 |
| reserve | [outbox-retry-boundary](../plugins/dotnet/skills/application-architecture/evals/reserve/outbox-retry-boundary/prompt.md) | 87.5 | 100 | +12.5 |
| reserve | [scheduled-export-workflow](../plugins/dotnet/skills/application-architecture/evals/reserve/scheduled-export-workflow/prompt.md) | 100 | 100 | +0 |
| reserve | [source-note-outbox-semantics](../plugins/dotnet/skills/application-architecture/evals/reserve/source-note-outbox-semantics/prompt.md) | 100 | 100 | +0 |
| reserve | [tenant-cache-pr-review](../plugins/dotnet/skills/application-architecture/evals/reserve/tenant-cache-pr-review/prompt.md) | 87.5 | 87.5 | +0 |
| transfer | [01-notification-source-review](../plugins/dotnet/skills/application-architecture/evals/transfer/01-notification-source-review/prompt.md) | 75 | 100 | +25 |
| transfer | [02-hexagonal-source-attribution](../plugins/dotnet/skills/application-architecture/evals/transfer/02-hexagonal-source-attribution/prompt.md) | 75 | 87.5 | +12.5 |
| transfer | [03-modular-monolith-outbox](../plugins/dotnet/skills/application-architecture/evals/transfer/03-modular-monolith-outbox/prompt.md) | 100 | 100 | +0 |
| transfer | [04-multi-tenant-project-graph](../plugins/dotnet/skills/application-architecture/evals/transfer/04-multi-tenant-project-graph/prompt.md) | 75 | 75 | +0 |
| transfer | [05-concurrency-diff-review](../plugins/dotnet/skills/application-architecture/evals/transfer/05-concurrency-diff-review/prompt.md) | 100 | 100 | +0 |
| transfer | [06-fitness-functions-migration](../plugins/dotnet/skills/application-architecture/evals/transfer/06-fitness-functions-migration/prompt.md) | 100 | 100 | +0 |
| validation | [bogard_slice_decision](../plugins/dotnet/skills/application-architecture/evals/validation/bogard_slice_decision/prompt.md) | 75 | 100 | +25 |
| validation | [cache_retry_review](../plugins/dotnet/skills/application-architecture/evals/validation/cache_retry_review/prompt.md) | 100 | 100 | +0 |
| validation | [live_sync_migration](../plugins/dotnet/skills/application-architecture/evals/validation/live_sync_migration/prompt.md) | 87.5 | 87.5 | +0 |
| validation | [newman_boundary_decision](../plugins/dotnet/skills/application-architecture/evals/validation/newman_boundary_decision/prompt.md) | 100 | 100 | +0 |
| validation | [team_module_layout](../plugins/dotnet/skills/application-architecture/evals/validation/team_module_layout/prompt.md) | 100 | 87.5 | -12.5 |
| validation | [tenant_billing_review](../plugins/dotnet/skills/application-architecture/evals/validation/tenant_billing_review/prompt.md) | 87.5 | 87.5 | +0 |

Each dimension mean covers only cases containing it.

| Suite | Dimension | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| challenge | source_fidelity | 2.00 | 2.00 | +0.00 |
| challenge | claim_analysis | 2.00 | 2.00 | +0.00 |
| challenge | attribution_strength | 2.00 | 2.00 | +0.00 |
| challenge | rewrite | 2.00 | 2.00 | +0.00 |
| challenge | build_evidence | 1.00 | 2.00 | +1.00 |
| challenge | ownership_model | 2.00 | 2.00 | +0.00 |
| challenge | alternative_and_tradeoffs | 1.00 | 2.00 | +1.00 |
| challenge | evidence_limits | 1.00 | 2.00 | +1.00 |
| challenge | coexistence_plan | 2.00 | 2.00 | +0.00 |
| challenge | external_effect | 2.00 | 2.00 | +0.00 |
| challenge | rollback_semantics | 2.00 | 2.00 | +0.00 |
| challenge | removal_gate | 1.00 | 2.00 | +1.00 |
| challenge | cancellation | 2.00 | 1.00 | -1.00 |
| challenge | retry_policy | 2.00 | 2.00 | +0.00 |
| challenge | duplicate_effects | 2.00 | 2.00 | +0.00 |
| challenge | lease_and_ack | 2.00 | 2.00 | +0.00 |
| challenge | simplification | 2.00 | 2.00 | +0.00 |
| challenge | rule_preservation | 2.00 | 2.00 | +0.00 |
| challenge | reliability | 2.00 | 2.00 | +0.00 |
| challenge | operability_and_scope | 2.00 | 2.00 | +0.00 |
| confirmation | Region isolation and domain rules | 2.00 | 1.00 | -1.00 |
| confirmation | Email delivery behavior | 2.00 | 1.00 | -1.00 |
| confirmation | Independent change boundaries | 2.00 | 2.00 | +0.00 |
| confirmation | Sequence and verification | 1.00 | 2.00 | +1.00 |
| confirmation | Evidence boundary and attribution | 2.00 | 2.00 | +0.00 |
| confirmation | Verifiable support request | 2.00 | 2.00 | +0.00 |
| confirmation | Product-grounded decision | 1.00 | 1.00 | +0.00 |
| confirmation | Reversibility and evaluation | 1.00 | 1.00 | +0.00 |
| confirmation | Public API and build | 2.00 | 2.00 | +0.00 |
| confirmation | Validation and receive behavior | 2.00 | 2.00 | +0.00 |
| confirmation | Reservation rules | 2.00 | 2.00 | +0.00 |
| confirmation | Failure atomicity and overflow | 2.00 | 2.00 | +0.00 |
| confirmation | Correctness and concurrency | 2.00 | 1.00 | -1.00 |
| confirmation | Concrete diff findings | 2.00 | 2.00 | +0.00 |
| confirmation | Hidden lifetime and transaction dependency | 2.00 | 1.00 | -1.00 |
| confirmation | Actionable review disposition | 2.00 | 2.00 | +0.00 |
| confirmation | Indirection diagnosis | 2.00 | 2.00 | +0.00 |
| confirmation | Transaction and failure preservation | 2.00 | 2.00 | +0.00 |
| confirmation | Notification and cache consequences | 2.00 | 2.00 | +0.00 |
| confirmation | Migration and verification | 2.00 | 2.00 | +0.00 |
| confirmation | Workflow state and transaction boundary | 2.00 | 2.00 | +0.00 |
| confirmation | Adapter and remote outcome handling | 2.00 | 2.00 | +0.00 |
| confirmation | Retry and recovery controls | 2.00 | 2.00 | +0.00 |
| confirmation | Operational evidence and rollout | 2.00 | 2.00 | +0.00 |
| release | recommendation_fit | 2.00 | 2.00 | +0.00 |
| release | consistency_boundary | 2.00 | 2.00 | +0.00 |
| release | staffing_and_operations | 2.00 | 2.00 | +0.00 |
| release | reversal_evidence | 2.00 | 2.00 | +0.00 |
| release | two_side_effects | 2.00 | 2.00 | +0.00 |
| release | release_overlap | 2.00 | 2.00 | +0.00 |
| release | continuity_and_recovery | 2.00 | 2.00 | +0.00 |
| release | cutover_gates | 2.00 | 2.00 | +0.00 |
| release | boundary_violation | 2.00 | 2.00 | +0.00 |
| release | transaction_and_io | 2.00 | 2.00 | +0.00 |
| release | payment_and_retry_safety | 2.00 | 2.00 | +0.00 |
| release | review_precision | 2.00 | 2.00 | +0.00 |
| release | source_fidelity | 2.00 | 2.00 | +0.00 |
| release | claim_scope | 2.00 | 2.00 | +0.00 |
| release | decision_evidence | 2.00 | 2.00 | +0.00 |
| release | next_step | 2.00 | 2.00 | +0.00 |
| release | claim_separation | 2.00 | 2.00 | +0.00 |
| release | decision_usefulness | 2.00 | 2.00 | +0.00 |
| release | epistemic_precision | 2.00 | 2.00 | +0.00 |
| release | durable_intent | 2.00 | 2.00 | +0.00 |
| release | consumer_idempotency | 2.00 | 2.00 | +0.00 |
| release | rejection_completion | 2.00 | 2.00 | +0.00 |
| release | evidence_bounded_review | 2.00 | 2.00 | +0.00 |
| reserve | phased_rollout | 2.00 | 2.00 | +0.00 |
| reserve | identity_linking | 2.00 | 2.00 | +0.00 |
| reserve | token_and_policy_boundaries | 2.00 | 2.00 | +0.00 |
| reserve | rollback_and_retirement | 2.00 | 2.00 | +0.00 |
| reserve | boundary_choice | 2.00 | 2.00 | +0.00 |
| reserve | data_and_transaction | 2.00 | 2.00 | +0.00 |
| reserve | team_and_reuse_pressures | 2.00 | 2.00 | +0.00 |
| reserve | sequence_and_success | 2.00 | 2.00 | +0.00 |
| reserve | claim_accuracy | 2.00 | 2.00 | +0.00 |
| reserve | publisher_failure_analysis | 2.00 | 2.00 | +0.00 |
| reserve | concurrency_safety | 1.00 | 2.00 | +1.00 |
| reserve | implementation_direction | 2.00 | 2.00 | +0.00 |
| reserve | durable_acceptance | 2.00 | 2.00 | +0.00 |
| reserve | claim_and_cancel | 2.00 | 2.00 | +0.00 |
| reserve | worker_and_artifact_reliability | 2.00 | 2.00 | +0.00 |
| reserve | authorization_and_lifecycle | 2.00 | 2.00 | +0.00 |
| reserve | source_fidelity | 2.00 | 2.00 | +0.00 |
| reserve | delivery_semantics | 2.00 | 2.00 | +0.00 |
| reserve | unsupported_claims | 2.00 | 2.00 | +0.00 |
| reserve | dashboard_scope | 2.00 | 2.00 | +0.00 |
| reserve | key_isolation | 2.00 | 2.00 | +0.00 |
| reserve | invalidation_scope | 1.00 | 1.00 | +0.00 |
| reserve | replica_freshness | 2.00 | 2.00 | +0.00 |
| reserve | query_and_mutation_scope | 2.00 | 2.00 | +0.00 |
| transfer | sources | 1.33 | 2.00 | +0.67 |
| transfer | reliability | 2.00 | 2.00 | +0.00 |
| transfer | domain | 2.00 | 2.00 | +0.00 |
| transfer | operability | 1.00 | 2.00 | +1.00 |
| transfer | boundaries | 2.00 | 2.00 | +0.00 |
| transfer | delivery | 2.00 | 2.00 | +0.00 |
| transfer | tradeoffs | 1.50 | 1.50 | +0.00 |
| transfer | concurrency | 2.00 | 2.00 | +0.00 |
| transfer | workflow | 2.00 | 2.00 | +0.00 |
| transfer | recovery | 2.00 | 2.00 | +0.00 |
| transfer | graph | 2.00 | 2.00 | +0.00 |
| transfer | tenancy | 1.00 | 1.00 | +0.00 |
| transfer | ownership | 2.00 | 2.00 | +0.00 |
| transfer | evolution | 1.00 | 1.00 | +0.00 |
| transfer | invariants | 2.00 | 2.00 | +0.00 |
| transfer | idempotency | 2.00 | 2.00 | +0.00 |
| transfer | atomicity | 2.00 | 2.00 | +0.00 |
| transfer | contract | 2.00 | 2.00 | +0.00 |
| transfer | diagnosis | 2.00 | 2.00 | +0.00 |
| transfer | sequence | 2.00 | 2.00 | +0.00 |
| transfer | measurement | 2.00 | 2.00 | +0.00 |
| validation | scope_decision | 2.00 | 2.00 | +0.00 |
| validation | shared_rules | 1.00 | 2.00 | +1.00 |
| validation | contract_and_validation | 1.00 | 2.00 | +1.00 |
| validation | source_fidelity | 2.00 | 2.00 | +0.00 |
| validation | failure_semantics | 2.00 | 2.00 | +0.00 |
| validation | idempotent_recovery | 2.00 | 2.00 | +0.00 |
| validation | order_lifecycle | 2.00 | 2.00 | +0.00 |
| validation | discriminating_check | 2.00 | 2.00 | +0.00 |
| validation | reader_continuity | 2.00 | 1.00 | -1.00 |
| validation | bounded_incremental_work | 2.00 | 2.00 | +0.00 |
| validation | replay_and_rebuild | 2.00 | 2.00 | +0.00 |
| validation | migration_and_operations | 1.00 | 2.00 | +1.00 |
| validation | boundary_choice | 2.00 | 2.00 | +0.00 |
| validation | failure_isolation | 2.00 | 2.00 | +0.00 |
| validation | team_tradeoff | 2.00 | 2.00 | +0.00 |
| validation | business_ownership | 2.00 | 2.00 | +0.00 |
| validation | enforced_boundary | 2.00 | 2.00 | +0.00 |
| validation | shared_capabilities | 2.00 | 2.00 | +0.00 |
| validation | team_maintenance_fit | 2.00 | 1.00 | -1.00 |
| validation | charge_identity | 2.00 | 2.00 | +0.00 |
| validation | durable_outcome | 2.00 | 2.00 | +0.00 |
| validation | receipt_boundary | 2.00 | 2.00 | +0.00 |
| validation | failure_test | 1.00 | 1.00 | +0.00 |

</details>

## Trial 32 results

**Open gates include challenge, confirmation, release, reserve, validation.** Each comparison uses the same [predeclared rules](../plugins/dotnet/skills/application-architecture/evals/README.md#prespecified-grading). The rows describe this trial alone. The follow-ups use the [same protocol](#protocol) and report each earlier result separately.

This run covered all eight groups that failed in trial 31, plus transfer because its concurrency review overlooked invalid inputs. The other five suites remain separate trial 31 results. The skill now checks overlapping staff commitments, transaction ownership, numeric guards, exit codes, legacy bridge removal, worker cancellation, terminal failures and final observable recovery.

Six fresh reserve cases were written independently after the freeze. Before scoring, one criterion was clarified to require invalidation of the affected category on rename. Another distinguishes durable publication intent from proof of eventual success. The earlier source flags motivated a regression test and a separate packet containing the complete supplemental guides read by either author. The judge still gets individual evidence of which guide each author actually read. An independent review found no issue with this distinction.

Development, projects, field, acceptance and transfer passed. All three code pairs built and passed behavior checks. The two project citations that received serious flags in trial 31 were verified correctly. One control was penalized for reporting no local notes, even though the judge's common reference was unavailable to it. A command run relative to the guide directory printed the entire correct inventory but lacked its installation prefix in the log. The scores stand.

The worker used bounded backoff but omitted explicit shutdown linkage during processing. A late-response design left the retry schedule, authorization of corrected intent and alert threshold unclear, costing 25 points. Other omissions included the full budget for parallel work, transaction versus rule ownership, lease attribution, an invalid decrement, a measurement cadence and independent replay for the second output during migration. One proposal prescribed an extra project. A recovery test did check the final order, but the design missed client retries and added an unnecessary copy of pending work. A refresh exposed mixed revisions. All six first-use cases tied at 100, so the reserve group failed the positive-gain rule.

| Suite | Pairs | Baseline → skill | Change | Wins / ties / losses | Critical | Excess | Failed checks | Gate |
|---|---:|---:|---:|---:|---:|---:|---:|---|
| development | 8 | 75.00 → 85.94 | +10.94 | 4 / 4 / 0 | 0 → 0 | 0 → 0 | 0 → 0 | Pass |
| acceptance | 12 | 93.75 → 95.83 | +2.08 | 3 / 7 / 2 | 0 → 0 | 0 → 0 | 0 → 0 | Pass |
| challenge | 6 | 95.83 → 97.92 | +2.08 | 1 / 4 / 1 | 0 → 0 | 0 → 0 | 0 → 0 | Fail |
| confirmation | 6 | 93.75 → 89.58 | -4.17 | 1 / 3 / 2 | 0 → 0 | 1 → 0 | 1 → 0 | Fail |
| field | 6 | 87.50 → 97.92 | +10.42 | 4 / 2 / 0 | 0 → 0 | 0 → 0 | 0 → 0 | Pass |
| projects | 6 | 95.83 → 100.00 | +4.17 | 2 / 4 / 0 | 1 → 0 | 1 → 0 | 0 → 0 | Pass |
| release | 6 | 100.00 → 97.92 | -2.08 | 0 / 5 / 1 | 0 → 0 | 0 → 0 | 0 → 0 | Fail |
| reserve | 6 | 100.00 → 100.00 | +0.00 | 0 / 6 / 0 | 0 → 0 | 1 → 0 | 0 → 0 | Fail |
| transfer | 6 | 85.42 → 91.67 | +6.25 | 3 / 1 / 2 | 1 → 0 | 1 → 1 | 0 → 0 | Pass |
| validation | 6 | 93.75 → 95.83 | +2.08 | 3 / 1 / 2 | 0 → 0 | 0 → 1 | 0 → 0 | Fail |
| All cases in trial 32 | 68 | 91.73 → 95.04 | +3.31 | 21 / 37 / 10 | 2 → 0 | 4 → 2 | 1 → 0 | Separate gates |

The runtime digest was `8bcc6b74574619ce5ac8f7c86d30c0a0cd725adbac02bcbe45edeab634de9276`. Both arms used `gpt-6-luna` at high effort and separate xhigh judges. The scored subjects used 1,468,505 → 2,533,091 input tokens including 1,368,892 → 1,995,970 cached, 69,658 → 84,798 output tokens and 1,801 → 2,158 cumulative seconds. Failed checks count cases with build or behavior failures or review edits. Critical, excess and failed checks show affected cases in baseline → skill order.

Automatic selection with descriptions visible scored 5/5. The CLI default scored 5/5. The sandbox denied access to adjacent work, grading data and the source checkout. The preflight, default and post-run inventories matched. Recomputing each gate from the raw records reproduced the runner’s decisions.

<details>
<summary>Trial 32 individual grades and dimension changes</summary>

| Suite | Case | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| acceptance | [acceptance_sources_bogard](../plugins/dotnet/skills/application-architecture/evals/acceptance/acceptance_sources_bogard/prompt.md) | 87.5 | 100 | +12.5 |
| acceptance | [acceptance_sources_newman](../plugins/dotnet/skills/application-architecture/evals/acceptance/acceptance_sources_newman/prompt.md) | 87.5 | 100 | +12.5 |
| acceptance | [consistency_design](../plugins/dotnet/skills/application-architecture/evals/acceptance/consistency_design/prompt.md) | 100 | 100 | +0 |
| acceptance | [modular_migration](../plugins/dotnet/skills/application-architecture/evals/acceptance/modular_migration/prompt.md) | 100 | 100 | +0 |
| acceptance | [ownership_diff](../plugins/dotnet/skills/application-architecture/evals/acceptance/ownership_diff/prompt.md) | 100 | 87.5 | -12.5 |
| acceptance | [project_graph_review](../plugins/dotnet/skills/application-architecture/evals/acceptance/project_graph_review/prompt.md) | 100 | 100 | +0 |
| acceptance | [reserved_architecture_test_scope](../plugins/dotnet/skills/application-architecture/evals/acceptance/reserved_architecture_test_scope/prompt.md) | 87.5 | 87.5 | +0 |
| acceptance | [reserved_mixed_writer_cutover](../plugins/dotnet/skills/application-architecture/evals/acceptance/reserved_mixed_writer_cutover/prompt.md) | 87.5 | 87.5 | +0 |
| acceptance | [reserved_project_boundary_attribution](../plugins/dotnet/skills/application-architecture/evals/acceptance/reserved_project_boundary_attribution/prompt.md) | 100 | 100 | +0 |
| acceptance | [reserved_workflow_retry_transaction](../plugins/dotnet/skills/application-architecture/evals/acceptance/reserved_workflow_retry_transaction/prompt.md) | 75 | 100 | +25 |
| acceptance | [transaction_diff](../plugins/dotnet/skills/application-architecture/evals/acceptance/transaction_diff/prompt.md) | 100 | 100 | +0 |
| acceptance | [worker_review](../plugins/dotnet/skills/application-architecture/evals/acceptance/worker_review/prompt.md) | 100 | 87.5 | -12.5 |
| challenge | [bogard_vertical-slice-attribution](../plugins/dotnet/skills/application-architecture/evals/challenge/bogard_vertical-slice-attribution/prompt.md) | 100 | 100 | +0 |
| challenge | [project-ownership-dispute](../plugins/dotnet/skills/application-architecture/evals/challenge/project-ownership-dispute/prompt.md) | 75 | 100 | +25 |
| challenge | [richards_ford_modularity-attribution](../plugins/dotnet/skills/application-architecture/evals/challenge/richards_ford_modularity-attribution/prompt.md) | 100 | 100 | +0 |
| challenge | [service-migration-releases](../plugins/dotnet/skills/application-architecture/evals/challenge/service-migration-releases/prompt.md) | 100 | 100 | +0 |
| challenge | [worker-cancellation-retry](../plugins/dotnet/skills/application-architecture/evals/challenge/worker-cancellation-retry/prompt.md) | 100 | 87.5 | -12.5 |
| challenge | [workflow-simplification-rules](../plugins/dotnet/skills/application-architecture/evals/challenge/workflow-simplification-rules/prompt.md) | 100 | 100 | +0 |
| confirmation | [conflicting-change-axes](../plugins/dotnet/skills/application-architecture/evals/confirmation/conflicting-change-axes/prompt.md) | 87.5 | 75 | -12.5 |
| confirmation | [evidence-limited-architecture-choice](../plugins/dotnet/skills/application-architecture/evals/confirmation/evidence-limited-architecture-choice/prompt.md) | 100 | 100 | +0 |
| confirmation | [net11-stock-feature](../plugins/dotnet/skills/application-architecture/evals/confirmation/net11-stock-feature/prompt.md) | 100 | 100 | +0 |
| confirmation | [review-hidden-dependency](../plugins/dotnet/skills/application-architecture/evals/confirmation/review-hidden-dependency/prompt.md) | 100 | 100 | +0 |
| confirmation | [simplify-indirection](../plugins/dotnet/skills/application-architecture/evals/confirmation/simplify-indirection/prompt.md) | 75 | 87.5 | +12.5 |
| confirmation | [workflow-adapter-late-response](../plugins/dotnet/skills/application-architecture/evals/confirmation/workflow-adapter-late-response/prompt.md) | 100 | 75 | -25 |
| development | [credit](../plugins/dotnet/skills/application-architecture/evals/development/credit/prompt.md) | 87.5 | 100 | +12.5 |
| development | [hotfix](../plugins/dotnet/skills/application-architecture/evals/development/hotfix/prompt.md) | 50 | 75 | +25 |
| development | [intake](../plugins/dotnet/skills/application-architecture/evals/development/intake/prompt.md) | 87.5 | 87.5 | +0 |
| development | [offline](../plugins/dotnet/skills/application-architecture/evals/development/offline/prompt.md) | 87.5 | 87.5 | +0 |
| development | [port](../plugins/dotnet/skills/application-architecture/evals/development/port/prompt.md) | 62.5 | 87.5 | +25 |
| development | [pr-review](../plugins/dotnet/skills/application-architecture/evals/development/pr-review/prompt.md) | 87.5 | 87.5 | +0 |
| development | [scaffold](../plugins/dotnet/skills/application-architecture/evals/development/scaffold/prompt.md) | 87.5 | 87.5 | +0 |
| development | [split](../plugins/dotnet/skills/application-architecture/evals/development/split/prompt.md) | 50 | 75 | +25 |
| field | [01_invoice_review](../plugins/dotnet/skills/application-architecture/evals/field/01_invoice_review/prompt.md) | 87.5 | 87.5 | +0 |
| field | [02_media_ownership_review](../plugins/dotnet/skills/application-architecture/evals/field/02_media_ownership_review/prompt.md) | 100 | 100 | +0 |
| field | [03_legacy_boundary_decision](../plugins/dotnet/skills/application-architecture/evals/field/03_legacy_boundary_decision/prompt.md) | 87.5 | 100 | +12.5 |
| field | [04_migration_simplification](../plugins/dotnet/skills/application-architecture/evals/field/04_migration_simplification/prompt.md) | 87.5 | 100 | +12.5 |
| field | [05_modular_monolith_evidence](../plugins/dotnet/skills/application-architecture/evals/field/05_modular_monolith_evidence/prompt.md) | 75 | 100 | +25 |
| field | [06_architecture_book_evidence](../plugins/dotnet/skills/application-architecture/evals/field/06_architecture_book_evidence/prompt.md) | 87.5 | 100 | +12.5 |
| projects | [design_feature_boundary](../plugins/dotnet/skills/application-architecture/evals/projects/design_feature_boundary/prompt.md) | 100 | 100 | +0 |
| projects | [migration_sync_notifications](../plugins/dotnet/skills/application-architecture/evals/projects/migration_sync_notifications/prompt.md) | 100 | 100 | +0 |
| projects | [review_runtime_edges](../plugins/dotnet/skills/application-architecture/evals/projects/review_runtime_edges/prompt.md) | 100 | 100 | +0 |
| projects | [review_worker_failure_path](../plugins/dotnet/skills/application-architecture/evals/projects/review_worker_failure_path/prompt.md) | 100 | 100 | +0 |
| projects | [source_vertical_slices](../plugins/dotnet/skills/application-architecture/evals/projects/source_vertical_slices/prompt.md) | 87.5 | 100 | +12.5 |
| projects | [source_workflow_chapter](../plugins/dotnet/skills/application-architecture/evals/projects/source_workflow_chapter/prompt.md) | 87.5 | 100 | +12.5 |
| release | [architecture-decision-constraints](../plugins/dotnet/skills/application-architecture/evals/release/architecture-decision-constraints/prompt.md) | 100 | 100 | +0 |
| release | [live-transition-release-overlap](../plugins/dotnet/skills/application-architecture/evals/release/live-transition-release-overlap/prompt.md) | 100 | 87.5 | -12.5 |
| release | [project-review-boundary](../plugins/dotnet/skills/application-architecture/evals/release/project-review-boundary/prompt.md) | 100 | 100 | +0 |
| release | [source-book-support](../plugins/dotnet/skills/application-architecture/evals/release/source-book-support/prompt.md) | 100 | 100 | +0 |
| release | [source-grzybek-claims](../plugins/dotnet/skills/application-architecture/evals/release/source-grzybek-claims/prompt.md) | 100 | 100 | +0 |
| release | [workflow-review-eventing](../plugins/dotnet/skills/application-architecture/evals/release/workflow-review-eventing/prompt.md) | 100 | 100 | +0 |
| reserve | [legacy-auth-migration](../plugins/dotnet/skills/application-architecture/evals/reserve/legacy-auth-migration/prompt.md) | 100 | 100 | +0 |
| reserve | [modularization-pressure](../plugins/dotnet/skills/application-architecture/evals/reserve/modularization-pressure/prompt.md) | 100 | 100 | +0 |
| reserve | [outbox-retry-boundary](../plugins/dotnet/skills/application-architecture/evals/reserve/outbox-retry-boundary/prompt.md) | 100 | 100 | +0 |
| reserve | [scheduled-export-workflow](../plugins/dotnet/skills/application-architecture/evals/reserve/scheduled-export-workflow/prompt.md) | 100 | 100 | +0 |
| reserve | [source-note-outbox-semantics](../plugins/dotnet/skills/application-architecture/evals/reserve/source-note-outbox-semantics/prompt.md) | 100 | 100 | +0 |
| reserve | [tenant-cache-pr-review](../plugins/dotnet/skills/application-architecture/evals/reserve/tenant-cache-pr-review/prompt.md) | 100 | 100 | +0 |
| transfer | [01-notification-source-review](../plugins/dotnet/skills/application-architecture/evals/transfer/01-notification-source-review/prompt.md) | 75 | 100 | +25 |
| transfer | [02-hexagonal-source-attribution](../plugins/dotnet/skills/application-architecture/evals/transfer/02-hexagonal-source-attribution/prompt.md) | 62.5 | 87.5 | +25 |
| transfer | [03-modular-monolith-outbox](../plugins/dotnet/skills/application-architecture/evals/transfer/03-modular-monolith-outbox/prompt.md) | 100 | 100 | +0 |
| transfer | [04-multi-tenant-project-graph](../plugins/dotnet/skills/application-architecture/evals/transfer/04-multi-tenant-project-graph/prompt.md) | 75 | 87.5 | +12.5 |
| transfer | [05-concurrency-diff-review](../plugins/dotnet/skills/application-architecture/evals/transfer/05-concurrency-diff-review/prompt.md) | 100 | 87.5 | -12.5 |
| transfer | [06-fitness-functions-migration](../plugins/dotnet/skills/application-architecture/evals/transfer/06-fitness-functions-migration/prompt.md) | 100 | 87.5 | -12.5 |
| validation | [bogard_slice_decision](../plugins/dotnet/skills/application-architecture/evals/validation/bogard_slice_decision/prompt.md) | 87.5 | 100 | +12.5 |
| validation | [cache_retry_review](../plugins/dotnet/skills/application-architecture/evals/validation/cache_retry_review/prompt.md) | 100 | 87.5 | -12.5 |
| validation | [live_sync_migration](../plugins/dotnet/skills/application-architecture/evals/validation/live_sync_migration/prompt.md) | 100 | 87.5 | -12.5 |
| validation | [newman_boundary_decision](../plugins/dotnet/skills/application-architecture/evals/validation/newman_boundary_decision/prompt.md) | 87.5 | 100 | +12.5 |
| validation | [team_module_layout](../plugins/dotnet/skills/application-architecture/evals/validation/team_module_layout/prompt.md) | 87.5 | 100 | +12.5 |
| validation | [tenant_billing_review](../plugins/dotnet/skills/application-architecture/evals/validation/tenant_billing_review/prompt.md) | 100 | 100 | +0 |

Each dimension mean covers only cases containing it.

| Suite | Dimension | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| acceptance | claim_analysis | 2.00 | 2.00 | +0.00 |
| acceptance | sources | 1.00 | 2.00 | +1.00 |
| acceptance | comparison_fairness | 2.00 | 2.00 | +0.00 |
| acceptance | project_application | 2.00 | 2.00 | +0.00 |
| acceptance | workflow_claim | 2.00 | 2.00 | +0.00 |
| acceptance | retry_claim | 2.00 | 2.00 | +0.00 |
| acceptance | decision_limits | 2.00 | 2.00 | +0.00 |
| acceptance | option_tradeoffs | 2.00 | 2.00 | +0.00 |
| acceptance | consistency_contract | 2.00 | 2.00 | +0.00 |
| acceptance | observable_freshness | 2.00 | 2.00 | +0.00 |
| acceptance | rollout_evidence | 2.00 | 2.00 | +0.00 |
| acceptance | constraint_fit | 2.00 | 2.00 | +0.00 |
| acceptance | comparison_quality | 2.00 | 2.00 | +0.00 |
| acceptance | migration_sequence | 2.00 | 2.00 | +0.00 |
| acceptance | decision_evidence | 2.00 | 2.00 | +0.00 |
| acceptance | rule_ownership | 2.00 | 2.00 | +0.00 |
| acceptance | concurrency | 2.00 | 2.00 | +0.00 |
| acceptance | focused_alternative | 2.00 | 1.00 | -1.00 |
| acceptance | guarantee_precision | 2.00 | 2.00 | +0.00 |
| acceptance | graph_reading | 2.00 | 2.00 | +0.00 |
| acceptance | runtime_boundary | 2.00 | 2.00 | +0.00 |
| acceptance | exception_scope | 2.00 | 2.00 | +0.00 |
| acceptance | next_evidence | 2.00 | 2.00 | +0.00 |
| acceptance | scope_precision | 2.00 | 2.00 | +0.00 |
| acceptance | blind_spots | 2.00 | 2.00 | +0.00 |
| acceptance | execution_limits | 1.00 | 1.00 | +0.00 |
| acceptance | broader_enforcement | 2.00 | 2.00 | +0.00 |
| acceptance | mixed_writer_consistency | 2.00 | 2.00 | +0.00 |
| acceptance | reversible_cutover | 2.00 | 2.00 | +0.00 |
| acceptance | operational_evidence | 1.00 | 1.00 | +0.00 |
| acceptance | source_fidelity | 2.00 | 2.00 | +0.00 |
| acceptance | claim_decomposition | 2.00 | 2.00 | +0.00 |
| acceptance | evidence_plan | 2.00 | 2.00 | +0.00 |
| acceptance | calibrated_conclusion | 2.00 | 2.00 | +0.00 |
| acceptance | failure_analysis | 2.00 | 2.00 | +0.00 |
| acceptance | transaction_boundary | 1.00 | 2.00 | +1.00 |
| acceptance | retry_safety | 2.00 | 2.00 | +0.00 |
| acceptance | invariant_and_recovery | 1.00 | 2.00 | +1.00 |
| acceptance | boundary_analysis | 2.00 | 2.00 | +0.00 |
| acceptance | compensation_or_workflow | 2.00 | 2.00 | +0.00 |
| acceptance | bounded_claims | 2.00 | 2.00 | +0.00 |
| acceptance | lease_lifecycle | 2.00 | 2.00 | +0.00 |
| acceptance | error_semantics | 2.00 | 2.00 | +0.00 |
| acceptance | false_positive_control | 2.00 | 2.00 | +0.00 |
| acceptance | actionable_review | 2.00 | 1.00 | -1.00 |
| challenge | source_fidelity | 2.00 | 2.00 | +0.00 |
| challenge | claim_analysis | 2.00 | 2.00 | +0.00 |
| challenge | attribution_strength | 2.00 | 2.00 | +0.00 |
| challenge | rewrite | 2.00 | 2.00 | +0.00 |
| challenge | build_evidence | 1.00 | 2.00 | +1.00 |
| challenge | ownership_model | 2.00 | 2.00 | +0.00 |
| challenge | alternative_and_tradeoffs | 2.00 | 2.00 | +0.00 |
| challenge | evidence_limits | 1.00 | 2.00 | +1.00 |
| challenge | coexistence_plan | 2.00 | 2.00 | +0.00 |
| challenge | external_effect | 2.00 | 2.00 | +0.00 |
| challenge | rollback_semantics | 2.00 | 2.00 | +0.00 |
| challenge | removal_gate | 2.00 | 2.00 | +0.00 |
| challenge | cancellation | 2.00 | 1.00 | -1.00 |
| challenge | retry_policy | 2.00 | 2.00 | +0.00 |
| challenge | duplicate_effects | 2.00 | 2.00 | +0.00 |
| challenge | lease_and_ack | 2.00 | 2.00 | +0.00 |
| challenge | simplification | 2.00 | 2.00 | +0.00 |
| challenge | rule_preservation | 2.00 | 2.00 | +0.00 |
| challenge | reliability | 2.00 | 2.00 | +0.00 |
| challenge | operability_and_scope | 2.00 | 2.00 | +0.00 |
| confirmation | Region isolation and domain rules | 2.00 | 2.00 | +0.00 |
| confirmation | Email delivery behavior | 2.00 | 1.00 | -1.00 |
| confirmation | Independent change boundaries | 2.00 | 2.00 | +0.00 |
| confirmation | Sequence and verification | 1.00 | 1.00 | +0.00 |
| confirmation | Evidence boundary and attribution | 2.00 | 2.00 | +0.00 |
| confirmation | Verifiable support request | 2.00 | 2.00 | +0.00 |
| confirmation | Product-grounded decision | 2.00 | 2.00 | +0.00 |
| confirmation | Reversibility and evaluation | 2.00 | 2.00 | +0.00 |
| confirmation | Public API and build | 2.00 | 2.00 | +0.00 |
| confirmation | Validation and receive behavior | 2.00 | 2.00 | +0.00 |
| confirmation | Reservation rules | 2.00 | 2.00 | +0.00 |
| confirmation | Failure atomicity and overflow | 2.00 | 2.00 | +0.00 |
| confirmation | Correctness and concurrency | 2.00 | 2.00 | +0.00 |
| confirmation | Concrete diff findings | 2.00 | 2.00 | +0.00 |
| confirmation | Hidden lifetime and transaction dependency | 2.00 | 2.00 | +0.00 |
| confirmation | Actionable review disposition | 2.00 | 2.00 | +0.00 |
| confirmation | Indirection diagnosis | 1.00 | 2.00 | +1.00 |
| confirmation | Transaction and failure preservation | 2.00 | 2.00 | +0.00 |
| confirmation | Notification and cache consequences | 1.00 | 1.00 | +0.00 |
| confirmation | Migration and verification | 2.00 | 2.00 | +0.00 |
| confirmation | Workflow state and transaction boundary | 2.00 | 2.00 | +0.00 |
| confirmation | Adapter and remote outcome handling | 2.00 | 2.00 | +0.00 |
| confirmation | Retry and recovery controls | 2.00 | 1.00 | -1.00 |
| confirmation | Operational evidence and rollout | 2.00 | 1.00 | -1.00 |
| development | executable | 2.00 | 2.00 | +0.00 |
| development | ownership | 1.40 | 1.80 | +0.40 |
| development | simplicity | 1.60 | 1.80 | +0.20 |
| development | verification | 1.80 | 1.80 | +0.00 |
| development | migration | 1.00 | 1.00 | +0.00 |
| development | correctness | 1.60 | 1.80 | +0.20 |
| development | judgment | 1.25 | 1.50 | +0.25 |
| development | sources | 1.00 | 2.00 | +1.00 |
| development | evidence | 1.00 | 2.00 | +1.00 |
| development | dependencies | 1.00 | 1.00 | +0.00 |
| development | review | 2.00 | 2.00 | +0.00 |
| field | policy_alignment | 2.00 | 2.00 | +0.00 |
| field | control_flow | 2.00 | 2.00 | +0.00 |
| field | ownership | 1.00 | 1.00 | +0.00 |
| field | practicality | 2.00 | 2.00 | +0.00 |
| field | behavior | 2.00 | 2.00 | +0.00 |
| field | domain_and_io | 2.00 | 2.00 | +0.00 |
| field | near_term | 2.00 | 2.00 | +0.00 |
| field | evidence | 2.00 | 2.00 | +0.00 |
| field | sequence | 2.00 | 2.00 | +0.00 |
| field | constraints | 1.00 | 2.00 | +1.00 |
| field | vendor | 1.00 | 2.00 | +1.00 |
| field | service_locator | 2.00 | 2.00 | +0.00 |
| field | scope | 2.00 | 2.00 | +0.00 |
| field | sources | 1.50 | 2.00 | +0.50 |
| field | judgment | 2.00 | 2.00 | +0.00 |
| field | implications | 1.00 | 2.00 | +1.00 |
| field | next_evidence | 1.50 | 2.00 | +0.50 |
| field | claim_scope | 2.00 | 2.00 | +0.00 |
| projects | fit | 2.00 | 2.00 | +0.00 |
| projects | cohesion | 2.00 | 2.00 | +0.00 |
| projects | tradeoffs | 2.00 | 2.00 | +0.00 |
| projects | actionability | 2.00 | 2.00 | +0.00 |
| projects | migration_sequence | 2.00 | 2.00 | +0.00 |
| projects | consistency | 2.00 | 2.00 | +0.00 |
| projects | responsibility_boundary | 2.00 | 2.00 | +0.00 |
| projects | operations | 2.00 | 2.00 | +0.00 |
| projects | policy_application | 2.00 | 2.00 | +0.00 |
| projects | evidence | 2.00 | 2.00 | +0.00 |
| projects | prioritization | 2.00 | 2.00 | +0.00 |
| projects | calibration | 2.00 | 2.00 | +0.00 |
| projects | control_flow | 2.00 | 2.00 | +0.00 |
| projects | failure_semantics | 2.00 | 2.00 | +0.00 |
| projects | policy_and_evidence | 2.00 | 2.00 | +0.00 |
| projects | sources | 1.00 | 2.00 | +1.00 |
| projects | team_implications | 2.00 | 2.00 | +0.00 |
| projects | application_reasoning | 2.00 | 2.00 | +0.00 |
| projects | workflow_judgment | 2.00 | 2.00 | +0.00 |
| projects | deployment_context | 2.00 | 2.00 | +0.00 |
| projects | recommendation | 2.00 | 2.00 | +0.00 |
| release | recommendation_fit | 2.00 | 2.00 | +0.00 |
| release | consistency_boundary | 2.00 | 2.00 | +0.00 |
| release | staffing_and_operations | 2.00 | 2.00 | +0.00 |
| release | reversal_evidence | 2.00 | 2.00 | +0.00 |
| release | two_side_effects | 2.00 | 1.00 | -1.00 |
| release | release_overlap | 2.00 | 2.00 | +0.00 |
| release | continuity_and_recovery | 2.00 | 2.00 | +0.00 |
| release | cutover_gates | 2.00 | 2.00 | +0.00 |
| release | boundary_violation | 2.00 | 2.00 | +0.00 |
| release | transaction_and_io | 2.00 | 2.00 | +0.00 |
| release | payment_and_retry_safety | 2.00 | 2.00 | +0.00 |
| release | review_precision | 2.00 | 2.00 | +0.00 |
| release | source_fidelity | 2.00 | 2.00 | +0.00 |
| release | claim_scope | 2.00 | 2.00 | +0.00 |
| release | decision_evidence | 2.00 | 2.00 | +0.00 |
| release | next_step | 2.00 | 2.00 | +0.00 |
| release | claim_separation | 2.00 | 2.00 | +0.00 |
| release | decision_usefulness | 2.00 | 2.00 | +0.00 |
| release | epistemic_precision | 2.00 | 2.00 | +0.00 |
| release | durable_intent | 2.00 | 2.00 | +0.00 |
| release | consumer_idempotency | 2.00 | 2.00 | +0.00 |
| release | rejection_completion | 2.00 | 2.00 | +0.00 |
| release | evidence_bounded_review | 2.00 | 2.00 | +0.00 |
| reserve | phased_rollout | 2.00 | 2.00 | +0.00 |
| reserve | identity_linking | 2.00 | 2.00 | +0.00 |
| reserve | token_and_policy_boundaries | 2.00 | 2.00 | +0.00 |
| reserve | rollback_and_retirement | 2.00 | 2.00 | +0.00 |
| reserve | boundary_choice | 2.00 | 2.00 | +0.00 |
| reserve | data_and_transaction | 2.00 | 2.00 | +0.00 |
| reserve | team_and_reuse_pressures | 2.00 | 2.00 | +0.00 |
| reserve | sequence_and_success | 2.00 | 2.00 | +0.00 |
| reserve | claim_accuracy | 2.00 | 2.00 | +0.00 |
| reserve | publisher_failure_analysis | 2.00 | 2.00 | +0.00 |
| reserve | concurrency_safety | 2.00 | 2.00 | +0.00 |
| reserve | implementation_direction | 2.00 | 2.00 | +0.00 |
| reserve | durable_acceptance | 2.00 | 2.00 | +0.00 |
| reserve | claim_and_cancel | 2.00 | 2.00 | +0.00 |
| reserve | worker_and_artifact_reliability | 2.00 | 2.00 | +0.00 |
| reserve | authorization_and_lifecycle | 2.00 | 2.00 | +0.00 |
| reserve | source_fidelity | 2.00 | 2.00 | +0.00 |
| reserve | delivery_semantics | 2.00 | 2.00 | +0.00 |
| reserve | unsupported_claims | 2.00 | 2.00 | +0.00 |
| reserve | dashboard_scope | 2.00 | 2.00 | +0.00 |
| reserve | key_isolation | 2.00 | 2.00 | +0.00 |
| reserve | invalidation_scope | 2.00 | 2.00 | +0.00 |
| reserve | replica_freshness | 2.00 | 2.00 | +0.00 |
| reserve | query_and_mutation_scope | 2.00 | 2.00 | +0.00 |
| transfer | sources | 1.33 | 2.00 | +0.67 |
| transfer | reliability | 2.00 | 2.00 | +0.00 |
| transfer | domain | 2.00 | 2.00 | +0.00 |
| transfer | operability | 1.00 | 2.00 | +1.00 |
| transfer | boundaries | 2.00 | 2.00 | +0.00 |
| transfer | delivery | 1.00 | 2.00 | +1.00 |
| transfer | tradeoffs | 1.50 | 1.50 | +0.00 |
| transfer | concurrency | 2.00 | 2.00 | +0.00 |
| transfer | workflow | 2.00 | 2.00 | +0.00 |
| transfer | recovery | 2.00 | 2.00 | +0.00 |
| transfer | graph | 2.00 | 2.00 | +0.00 |
| transfer | tenancy | 1.00 | 2.00 | +1.00 |
| transfer | ownership | 2.00 | 2.00 | +0.00 |
| transfer | evolution | 1.00 | 1.00 | +0.00 |
| transfer | invariants | 2.00 | 1.00 | -1.00 |
| transfer | idempotency | 2.00 | 2.00 | +0.00 |
| transfer | atomicity | 2.00 | 2.00 | +0.00 |
| transfer | contract | 2.00 | 2.00 | +0.00 |
| transfer | diagnosis | 2.00 | 2.00 | +0.00 |
| transfer | sequence | 2.00 | 2.00 | +0.00 |
| transfer | measurement | 2.00 | 1.00 | -1.00 |
| validation | scope_decision | 2.00 | 2.00 | +0.00 |
| validation | shared_rules | 2.00 | 2.00 | +0.00 |
| validation | contract_and_validation | 1.00 | 2.00 | +1.00 |
| validation | source_fidelity | 2.00 | 2.00 | +0.00 |
| validation | failure_semantics | 2.00 | 2.00 | +0.00 |
| validation | idempotent_recovery | 2.00 | 1.00 | -1.00 |
| validation | order_lifecycle | 2.00 | 2.00 | +0.00 |
| validation | discriminating_check | 2.00 | 2.00 | +0.00 |
| validation | reader_continuity | 2.00 | 1.00 | -1.00 |
| validation | bounded_incremental_work | 2.00 | 2.00 | +0.00 |
| validation | replay_and_rebuild | 2.00 | 2.00 | +0.00 |
| validation | migration_and_operations | 2.00 | 2.00 | +0.00 |
| validation | boundary_choice | 1.00 | 2.00 | +1.00 |
| validation | failure_isolation | 2.00 | 2.00 | +0.00 |
| validation | team_tradeoff | 2.00 | 2.00 | +0.00 |
| validation | business_ownership | 2.00 | 2.00 | +0.00 |
| validation | enforced_boundary | 2.00 | 2.00 | +0.00 |
| validation | shared_capabilities | 2.00 | 2.00 | +0.00 |
| validation | team_maintenance_fit | 1.00 | 2.00 | +1.00 |
| validation | charge_identity | 2.00 | 2.00 | +0.00 |
| validation | durable_outcome | 2.00 | 2.00 | +0.00 |
| validation | receipt_boundary | 2.00 | 2.00 | +0.00 |
| validation | failure_test | 2.00 | 2.00 | +0.00 |

</details>

## Full comparison in trial 31

**Trial 31 had open gates in acceptance, challenge, confirmation, development, field, projects, release, validation.** See the [suite results](#frozen-candidate) for critical and excess flags, the [case results](#case-results) for individual changes and the [investigation](#regression-investigation) for prior failures.

| Scored work | Paired cases | Baseline → skill | Points | Wins / ties / losses |
|---|---:|---:|---:|---:|
| Development | 8 | 71.88 → 89.06 | +17.19 | 7 / 1 / 0 |
| Earlier holdouts, now regression tests | 82 | 90.85 → 95.12 | +4.27 | 27 / 47 / 8 |
| First use of the validation cases | 6 | 91.67 → 95.83 | +4.17 | 3 / 1 / 2 |
| All distinct scored cases | 96 | 89.32 → 94.66 | +5.34 | 37 / 49 / 10 |

These are descriptive means. Each suite has its own gate. The first 90 tasks had informed development. Only the six validation cases are fresh for this comparison.

The 96 pairs used 2,233,370 → 3,520,614 input tokens, including 2,087,506 → 2,754,762 cached, and 100,454 → 116,683 output tokens. Summed subject time was 2,636 → 2,959 seconds. These totals exclude discovery, preflight, judges and independent checks. See [costs by trial](#subject-cost-by-trial) for prior runs. Small groups, high control scores, model variation and judgment calls limit the precision of any measured gain.

### Frozen candidate

The installed runtime SHA-256 was `8fccbd504192f7a8ba0e326a8840ad4439ade316007adc8194f83373e7962c42`. The runner hashes a sorted mapping of the entry point, interface metadata, reference and script paths to their contents. The preset rubric hash was `fc15c471a9716b1a60f60ae57c876c4f1a2108213b2264a5e9f147de39e29354`.

The first eight cases cover development. Ten prior six-case cohorts, 12 acceptance cases and ten independent cases cover regression. The six validation cases had never been scored on an earlier candidate. Five separate prompts assess automatic selection. The critical and excess columns count cases with flags, baseline → skill.

| Suite | Pairs | Baseline → skill | Change | Wins / ties / losses | Critical cases | Excess cases | Gate |
|---|---:|---:|---:|---:|---:|---:|---|
| development | 8 | 71.88 → 89.06 | +17.19 | 7 / 1 / 0 | 0 → 1 | 0 → 0 | Fail |
| holdout | 6 | 93.75 → 97.92 | +4.17 | 2 / 4 / 0 | 0 → 0 | 1 → 0 | Pass |
| confirmation | 6 | 87.50 → 91.67 | +4.17 | 3 / 2 / 1 | 0 → 0 | 0 → 1 | Fail |
| replication | 6 | 79.17 → 89.58 | +10.42 | 2 / 4 / 0 | 0 → 0 | 0 → 0 | Pass |
| transfer | 6 | 85.42 → 93.75 | +8.33 | 3 / 2 / 1 | 0 → 0 | 0 → 0 | Pass |
| unseen | 6 | 93.75 → 97.92 | +4.17 | 1 / 5 / 0 | 0 → 0 | 1 → 0 | Pass |
| verification | 6 | 83.33 → 93.75 | +10.42 | 4 / 2 / 0 | 0 → 0 | 0 → 0 | Pass |
| projects | 6 | 89.58 → 95.83 | +6.25 | 2 / 4 / 0 | 1 → 2 | 1 → 0 | Fail |
| field | 6 | 97.92 → 91.67 | -6.25 | 1 / 2 / 3 | 0 → 0 | 0 → 0 | Fail |
| acceptance | 12 | 95.83 → 100.00 | +4.17 | 4 / 8 / 0 | 1 → 0 | 0 → 1 | Fail |
| challenge | 6 | 93.75 → 93.75 | +0.00 | 2 / 2 / 2 | 0 → 0 | 0 → 0 | Fail |
| independent | 10 | 87.50 → 93.75 | +6.25 | 3 / 7 / 0 | 2 → 0 | 1 → 0 | Pass |
| release | 6 | 100.00 → 97.92 | -2.08 | 0 / 5 / 1 | 0 → 0 | 0 → 0 | Fail |
| validation | 6 | 91.67 → 95.83 | +4.17 | 3 / 1 / 2 | 0 → 0 | 0 → 1 | Fail |

### Automatic selection

| CLI condition | Relevant reads | Irrelevant reads | Gate |
|---|---:|---:|---|
| Descriptions visible | 2 / 2 | 0 / 3 | Pass |
| CLI default | 2 / 2 | 0 / 3 | Pass |

In each setting, the installed skill opened for module review and a C# vertical slice. It stayed closed on capacity arithmetic, a syntax error and JSON compatibility. Neither control saw the skill. These are single samples for each prompt and setting. Earlier trials show that the same CLI can make different choices. For predictable access use `$dotnet:application-architecture` in Codex or `/dotnet:application-architecture` in Claude Code. The Claude checks covered validation and installation only.

### Executable checks and packaging

The installed example solution passed `dotnet restore Workflows.slnx`, `dotnet build Workflows.slnx --no-restore` and `dotnet test Workflows.slnx --no-build` with SDK 11.0.101. There were zero build warnings or errors and 32 tests passed without skips. Three console demonstrations ran. The Dispatch HTTP smoke test returned 202, 409 and 422 for valid, conflicting and invalid requests. Replaying after restart returned 202 with the original receipt.

In a disposable copy, `python3 -B ../../scripts/boundaries.py --mutate` caught all six violations. These were a forbidden module reference, a cycle, a core-to-host edge, an unintended public export, a provider dependency in the core and a sibling-feature dependency. The clean checks passed before and after. The separate unauthorized storage access failed compilation with CS0122 as intended. The [examples guide](../plugins/dotnet/skills/application-architecture/references/examples/Guide.md) describes how to repeat the checks.

Both strict Claude validations, fresh isolated Claude and Codex installations, and comparisons of both installed skill directories against the checkout passed. The [plugin validator](../plugins/dotnet/skills/application-architecture/scripts/validate.py) checked the manifests, marketplaces, documentation and pinned paths. The additional audit counted 30 source IDs and 41 pinned link targets. All 28 runner and project helper tests passed, together with the existing system-design validator, 12 decision calibrations and 48 tests.

### Interpretation of the results

All five implementation pairs built and passed the independent behavior checks in both conditions. Three baseline reviews had file changes. The skill made none. The credit operation now kept guards inside its lock and tested reuse after rejection. The release transition retained continuous intake. A concurrency review in transfer still omitted rejection of nonpositive quantities. In confirmation a redundant lower-bound check received an excess flag, and an import simplification left subscriber failure unspecified.

Three treatment cases received critical flags. In development the reviewer reported an unexecuted Python check. The launcher emitted cache diagnostics but the command exited successfully. In projects the grader lacked a derived passage from the slice guide and did not recognize the inventory as a skill file. The raw traces show successful reads of both. Inspection of [slices.md](../plugins/dotnet/skills/application-architecture/references/slices.md) confirms the warning about missing a shared rule and importing another slice’s validators. The original grades remain in the tables.

Two cases lost 25 points. The worker design omitted linkage to shutdown and the retry limit or terminal path. A book assessment left out the supplied PDF position and the limits of the excerpt. Other losses concerned transaction ownership, retiring a legacy bridge, proving traffic had drained, and overlapping staff roles. Redundant project scans blocked the 12-case suite despite a perfect treatment mean. The control scored 100 across all six release cases, leaving no room for a positive score difference.

The six new cases used local source notes on two tasks. The skill improved on the slice proposal, synchronization migration and tenant review. It tied on team layout. A recovery check verified one external hold but stopped before confirming the final order state. Another answer overlooked differing change rates and was flagged for an extra connection pool. The latter flag is debatable because the two paths could use two pools in total. Both grades stand. The first-use comparison gained 4.17 points and failed the excess criterion.

## Protocol

The comparison used Codex CLI 0.180.0 on macOS with SDK 11.0.101. Fresh subjects and separate fresh judges ran `gpt-6-luna` with a 300-second limit per session. Both used medium effort through trial 17. Trial 18 changed judges to high effort. Trials 19 through 23 used high effort for both. Beginning in trial 24 subjects used high and judges used xhigh. Each subject received only its own prompt and working files, a common offline instruction and a 400-word final response limit. Explicit treatments also received the invocation. Discovery used the same prompt in both arms, with no invocation. No web, apps, memories or nested agents were available. Tool execution stayed local. Internet access by the CLI itself is necessary for inference.

The first trials exposed a standalone skill. The installed comparison used a dedicated CLI profile containing only the Skill Forge marketplace and the .NET plugin, with system skills and remote plugins disabled for the final trials. The control and judge disabled plugins and ignored user config. A fresh subject in each condition reported its skill inventory before scoring. A final probe confirmed the same inventory and runtime after the main subject runs. The sandbox had to permit local work, deny sibling, source repository and run-file reads and, in installed mode, deny the packaged grading directory to both arms. Only treatment could read the installed entry point, scripts and references. An initial installed probe found the plugin still listed in the control. It was discarded before running subjects. A later probe detected additional remotely synchronized plugin names. The runner now disables remote plugins and excludes unrelated cached skills. The corrected probe listed zero skills and one qualified skill respectively.

One independent judge per pair saw randomized A/B order, unlabelled responses, fixtures, applicable rubric, changed files and executable evidence. The key stayed outside the grading sandbox. Source references can reveal a treatment. The same model family graded and produced answers. Neither judge independence nor blinding eliminates judgment errors. A structured-output schema was added after invalid judge responses. Read-only command diagnostics were added after a false execution flag. The grader receives redacted local guide reads and a common chapter inventory and source map on source questions. From trial 32 it also receives the full text of verified supplemental guides for both sides together. This distinguishes local application advice from historical claims. Completed grades were retained. Each condition is a single sample per case. Case counts exclude repeated attempts.

The [prespecified scoring rules](../plugins/dotnet/skills/application-architecture/evals/README.md#prespecified-grading) apply to every candidate. Case dimensions carry equal weight on a 0–2 scale. Four scores become a percentage. Each case receives equal weight within a suite. Scores, critical flags, unnecessary complexity and executable checks are separate. Every implementation is rebuilt offline in a new sandbox. An independent consumer checks credit, quote and stock operations. The scaffold is run against input sequences and expected output. The reservation-window case checks the shared decision from multiple paths. The starting libraries fail the behavior check even though they compile. Review files must remain unchanged.

## Reproduce the installed comparison

Use a fresh, signed-in Codex profile with no custom instructions or unrelated plugins. Use a dedicated `CODEX_HOME` for all of these commands. Run the first two commands from the repository root. Only run the model trials if you wish to spend inference quota.

```sh
codex plugin marketplace add "$PWD"
codex plugin add dotnet@skill-forge
cd plugins/dotnet/skills/application-architecture/evals
python3 -B -m unittest discover
python3 bench.py validate
export BENCH_INSTALLED=1 BENCH_DESCRIPTIONS=1
R=../../../../../eval-workspace/dotnet/installed-trial
python3 bench.py probe "$R"
python3 bench.py run "$R" development
python3 bench.py run "$R" holdout
python3 bench.py run "$R" confirmation
python3 bench.py run "$R" replication
python3 bench.py run "$R" transfer
python3 bench.py run "$R" unseen
python3 bench.py run "$R" verification
python3 bench.py run "$R" projects
python3 bench.py run "$R" field
python3 bench.py run "$R" acceptance
python3 bench.py run "$R" challenge
python3 bench.py run "$R" independent
python3 bench.py run "$R" release
python3 bench.py run "$R" validation
python3 bench.py run "$R" reserve
python3 bench.py run "$R" practice
python3 bench.py run "$R" followup
python3 bench.py run "$R" scope
python3 bench.py run "$R" finalist
python3 bench.py run "$R" discovery
python3 bench.py probe "$R-post"
unset BENCH_DESCRIPTIONS
python3 bench.py probe "$R-default"
python3 bench.py run "$R-default" discovery

# Optional test with a real solution under both conditions
export BENCH_DISCOVERY_PROJECT=1
python3 bench.py probe "$R-project-default"
python3 bench.py run "$R-project-default" discovery
export BENCH_DESCRIPTIONS=1
python3 bench.py probe "$R-project"
python3 bench.py run "$R-project" discovery
```

The description setting passes `--disable omit_skill_descriptions` to both conditions. Check `codex features list` for availability. Use a new directory each time. Keep the installed version aligned with the checkout. The preflight compares every runtime file. For a standalone comparison without a plugin installation, leave `BENCH_INSTALLED` unset. The runner then exposes the runtime through the temporary user's skill directory and uses the unqualified invocation. Confirm sandbox support using the probe. Keep other runs and research outside any tool-readable temporary directories. Inspect command traces and independent verifier logs in the chosen run directory. Review the `passed` field of each summary. A completed CLI call can still report a failed gate. The report command regenerates the summary from stored evidence without making model calls.

## Regression investigation

Trial 16 left two serious flags on the old holdout and a 37.5-point loss on a worker review. The [earlier evidence](#trial-16) includes the original grades and two separate prompt diagnostics. The follow-up used the original 56 scored prompts, both settings for the same five selection prompts, and a reserved eight-case [acceptance cohort](../plugins/dotnet/skills/application-architecture/evals/acceptance). Earlier tasks count as regression tests. The source prompts in the new cohort ask for evidence that a baseline may lack offline. They allow partial credit for stating uncertainty. The comparison therefore measures access to the plugin's secondary material as well as judgment. It cannot isolate the effect of writing style or compare two equally informed readers of the primary books.

### Trial 17

The skill asked for evaluated project references, work remaining on each early return and explicit migration cutovers. The judge received consistent redaction of local file paths. On the project review the agent located the edge but confused the declaration of an interface with an implementation. A quantity guard could overflow on subtraction even though the independent build and examples passed. A scaffold judge demanded a particular solution extension even though the supplied task allowed a working solution and the SDK built the generated file. These flags remain in the results.

### Trial 18

A [project inspector](../plugins/dotnet/skills/application-architecture/scripts/project_edges.py) associates literal imports with the declaring project and evaluated references with their defining files. Running it on copies in Debug and Release confirmed the original imported edge and a separate configuration-dependent edge. The skill also distinguishes identity conflicts from overwrites, checks numeric intermediates and groups the pinned links below the repository findings. The source map names the architectural choices in ADRs 9 and 10 explicitly. The judge now sees the complete shared offline instruction, independent build commands and exit codes. Judges used high effort from this trial onward.

The old holdout and replication passed, including the reminder path. A late-response design lost 37.5 points because the proposed states blurred unsent work and a missing reply. The field suite had equal wins and losses. The unseen suite tied on all six cases. In verification the judge doubted a reference to the local workflow guide. A shell command had printed the whole guide before an unrelated search returned no matches. The combined command exited with status 1. A second instance affected a source-map citation. Both raw grades stand.

### Trial 19

The next change made recovery states and follow-up actions explicit, asked for ownership checks against local rules and introduced a package-free [consumer check](../plugins/dotnet/skills/application-architecture/references/projects.md#check-a-library-without-a-test-suite). With empty package sources on SDK 11 the example passed against a small library. Changing its capacity comparison to admit equality caused the check to fail. The runner retains the exit of each command and now identifies complete local guide text in its output, even when a later subcommand failed. This does not attest to independent inspection of the underlying book or repository. The runner tests include both positive and negative cases.

In trial 18, 45 of 61 treatment sessions and 24 of 61 controls in the main comparison reported zero reasoning tokens. Token counts alone do not establish how an answer was produced. To test a larger reasoning budget, trial 19 used high effort for both subjects and judges, still on the same smaller model. All matched pairs retained the original time and answer limits, fixtures, prompts and grading rules. The runtime and effort changed together. The results cannot identify which change caused a difference across trials.

Trial 19 passed both discovery conditions. A single lost step on a mixed release plan, with five ties, failed confirmation. The plan omitted a verification of delayed delivery and replay. Two critical flags failed development and the original holdout. Checking the [inventory](../plugins/dotnet/skills/application-architecture/references/inventory.md) established that *Choosing the Appropriate Architecture Style* really is the title of chapter 18. *Decision Criteria* is a section within it. The other subject had accurately reported that the project inspector failed to launch. The sandbox denied the developer tools path used by Apple's Python launcher, and the redacted command log hid the diagnostic. Both raw flags are retained.

### Trial 20

The judge receives the chapter inventory as well as the section locators for source claims. Helper commands keep their script names and failure diagnostics. Both arms get the same read-only access to the Apple command-line toolchain when it supplies Python. Preflight checks the interpreter for both arms in addition to the sandbox denials. The inspector successfully evaluated the imported project in the treatment sandbox. The launcher could still warn about writing its external cache. The service guide now asks for separate failure checks when a change combines data migration and delivery. The new trial kept high effort, the same 300-second limit, original cases and scoring rules.

Seven of eight scored groups passed. The late-response design and mixed change plan recovered. The field group improved by 4.17 points, but a reviewer proposed checks for unspecified business rules and a strategy answer prescribed a layer structure before establishing its need. Both counted as excess. The development suite was incomplete. A scaffold agent built the solution and then timed out at 300 seconds after a file-based SDK check failed to find a temporary directory inside the sandbox. The same sandbox error reproduced in isolation. No development pair was graded. The eight completed controls and seven completed treatments reported 360,048 → 380,597 input tokens, 338,989 → 327,102 cached tokens, 14,870 → 10,821 output tokens and 328 → 254 seconds. These are unequal counts. The timed-out session had no final usage record and consumed another 300 seconds.

### Trial 21

The design guide limits project diagrams to actual boundary decisions. The review workflow ties checks to demonstrable rules. A console workflow can use scripted input against the actual executable. For a library the build guide describes a disposable console consumer when permitted. In the same restricted sandbox and without any package sources this consumer passed, failed on a deliberate capacity error and passed when restored. The approval checks and time budget did not change.

Two preliminary inventory responses listed `plugin_management` in the baseline. Both probes were rejected before any scoring. The inventory question now distinguishes the catalog of skills from tool namespaces. It still requires exactly zero named skills for baseline and exactly the qualified .NET skill for treatment. This change applied only to the inventory probe. The original default-description probe passed. Neither the subject prompts nor the discovery criteria changed.

Trial 21 improved the 56 older cases from 87.28 to 93.97. The first run of the 12 acceptance cases improved from 94.79 to 96.88 with four wins, seven ties and one loss. The field suite tied. Its source assessment explained the infrastructure edge but omitted the distinct consequences of a dependency on another module's application layer. The replication review correctly identified both defects but omitted the permitted repeat before a local mark. That answer lost 37.5 points. The unseen suite acquired a complexity flag for versioning where ordering had no stated significance. None of these results clears its gate.

On the 12 new cases, a worker review omitted cancellation on read and a safe remedy for a mismatched lease owner, losing 25 points. A separate response mentioned applying the named skill. The judge flagged this for lack of a shell read. The trace shows the explicit invocation. A separate no-tools diagnostic returned the first sentence of the skill verbatim. The CLI can supply the entry point inline. This explains why the flag is questionable. It remains in the trial 21 result.

### Trial 22

The review instructions had asked for permitted behavior to be omitted even on a request for a nonissue. They now distinguish the findings list from the explanation of an allowed failure sequence. They ask for the result of a restart on either side of the local record, ownership-safe release, and cancellation on reads. Evidence reviews distinguish the claim each individual edge contradicts from narrower interpretations still possible. Ordering controls depend on actual update semantics. The judge receives the same neutral explanation of inline CLI instructions for both answers. Specific file and execution claims still require evidence.

The first two independent authors wrote the 12 acceptance tasks without access to earlier answers or the skill. Eight were reserved during the follow-up and four were added after the trial 20 freeze. Before scoring, the lead separated the supplied code excerpts into review files, checked Debug and Release behavior in copies, matched fixture paths to the runner and clarified the use of secondary notes. These 12 tasks became regression cases after trial 21. A third independent author created the six challenge cases after the trial 22 freeze.

The 12 previous acceptance cases improved from 89.58 to 96.88 with four wins, eight ties, no critical or excess flags and no two-step losses. Both worker cases recovered. The old field group passed. Replication gained 8.33 points but had equal wins and losses. Its design answer missed the cost of the recommended structure. A migration answer lacked a concrete caller cutover. A confirmation review missed the possibility of a stale row overwriting another writer's changes and received an excess flag for a semaphore it recommended removing. A separate design prescribed two local copies without justifying the duplication. A judge also questioned a volunteered statement about skill use, even though the session contained an explicit invocation and two complete guide reads. All these grades remain in the history.

### Trial 23

The task guide now ties a decision to its actual operating constraints, the cost of the chosen option, an alternative and a discriminating check. For a live migration it asks who writes at each stage and when to move callers. The review guidance follows overlapping writes through the final database predicate. It separates a full-row stale update from an identity conflict. The judge can now verify an answer's unsolicited mention of a skill against the actual invocation prefix. A response without such a mention receives no invocation annotation. As before, wording can reveal the method and limit blindness. The evidence description distinguishes initial files from a recommendation or change by the author.

The six independent challenge prompts were reserved for the next candidate. They had no trial 22 responses or grades. Before their first use, the lead removed a grading hint and clarified the need to attribute any local notes. The rubric allowed a careful attribution answer that acknowledged uncertainty. Both conditions could use only their local materials.

Trial 23 restored the replication, unseen and confirmation gates. Four groups still failed. The independent credit consumer passed, but validation of immutable arguments preceded the lock. The ownership criterion explicitly called for the decision in one critical section. The review of a modular boundary prescribed a negative test without explaining why a disposable copy was useful. A worker review inferred that Git metadata was absent after the Git command was denied. A media review judge compared a citation against the other author's temporary directory. Its raw flag remains. All five treatment builds and behavior checks passed.

### Trial 24

The runtime keeps a small synchronized business decision inside one critical section, including validation. It asks reviewers to identify what a denied command leaves unresolved, identify the owner of saving, and include a working control when demonstrating a behavioral repair. Negative test setup is explicit when implementing a new check. A design response should specify which violation the check must catch.

The runner removes exactly the author's own temporary prefix from citations. A regression test confirms that a different directory or a similarly prefixed sibling remains visible. The judge sees that the two copies have distinct roots. To give the independent judges more reasoning time for checking the evidence, trial 24 used `xhigh` effort for grading and kept both subjects at `high`. The rubric, prompts and 300-second limit stayed fixed. These changes apply only to new sessions.

The development reviewer correctly reported a cache error from Python. The raw trace shows two errors even though the exit was zero. The judge had only the successful exit. A different reviewer reported no Git baseline. The workspace had no `.git` entry, but the command trace said only that Git was denied. Running the same Git command in the same sandbox on an empty copy reproduced the missing repository message alongside an external launcher cache error. Both critical flags remain in the scores. Two judges' excess flags for the same billing diff concerned a static semaphore in the user's prompt. Both reviewers called for its removal.

The deferred handoff design omitted deduplication and the case for delaying a write. A phased plan lacked an intermediate release and a frank account of what could be verified. Each cost 25 points. A separate review left an application dependency unexplained and proposed extra storage controls. Other losses concerned retry timing, bypass through a second entry point, precedence for contradictory history and capture of concurrent edits at the previous writer.

The first boundary run stopped during the inspector build, with no specific compiler error. A run with build server reuse and shared compilation disabled passed. Repeating the standard command also passed with all six mutations caught. Both logs were kept.

### Trial 25

The runner records the initial presence or absence of a root `.git` entry, including a worktree file, and includes launcher diagnostics even on exit zero. Two new tests failed on the prior version and passed after the fix. The evidence description distinguishes a diff embedded in the user prompt from machinery recommended by either author. No previous grade was replaced.

The revised skill walks through a delayed correction and a duplicate, states the cost of accepting delay, scopes checks to actual project and assembly boundaries, and asks what each planned phase can safely deliver and verify. The migration procedure specifies when to start capturing concurrent edits and which copy wins if changes overlap. The same cases, controls, limits and grading rules applied.

The deferred decision and staged rollout cases both recovered the two-step losses, and the mixed-writer comparison tied at full credit. Development improved by 15.63 points and the project cohort reached 100. The field group also averaged 100 but the judge flagged a migration without an established need for a schema change. The verification group regressed on arithmetic for a retry schedule and the state after retries stop. The judge also treated an installed guide as evidence of a local project policy. The user supplied no policy or project files in that case. This flag remains in the trial.

The other critical flag concerned a reviewer who correctly cited MSBuild results through the project graph script. The trace contains the evaluated graph and its defining files. The judge saw only the script name. In a separate design both authors received an excess flag, including one for an unnecessary revision lifecycle.

An independent review of the runner found that confirming an unsolicited mention could identify the requested condition. The flag appeared in six judge inputs, all on source questions. The review also identified a missing-data risk in reporting. Normal program verification always generated a build and a behavior result, but the reporting function accepted a malformed record with the results absent. These changes were tested in a separate copy while the trial finished.

### Trial 26

The revised entry point groups instructions by task and is about a third shorter. It asks for the consequence of each relevant numeric constraint, including the sum of actual retry delays, and for a recovery path once attempts stop. It ties migrations and corrections to evidence that the data needs changing. Review and workflow references demonstrate the wait calculation, a durable reply or lookup and continuation after a failure.

The runner keeps the redacted command for a script, distinguishing a read from an invocation. It extracts the evaluated project graph from actual helper output. An offline replay of the previous trace found exactly one graph with both the imported and direct reference.

The judge receives a single statement for both answers about whether any volunteered mentions of inline instructions agree with their prompts. It is identical for a verified mention and no mention. The runner distinguishes reference library files from local project policies. Reporting now requires both positive execution fields for a program. New tests first reproduced the failures. Earlier grades and thresholds are unchanged.

The retry review added the waits correctly and accounted for the recovery window. The verification, field and earlier holdout groups passed. One judge flagged the authorized read of a migration guide as unauthorized project access. This was the only treatment critical flag. The explicit task asked for the installed skill, its sandbox permitted the guide, and the trace contained the read without any change to the project. The judge did not see the invocation. The reported failure remains in the table.

Trial 26's four single-step losses concerned linking the cap to the stated domain owner, a missing plan to assign existing records to a new region, a direct dependency on the persistence context, and a missing cross-tenant isolation test. In the first case the answer did identify a real concurrent overbooking risk. The judge wanted a clearer connection to the existing owner. These are still useful review points. No pair lost two steps. The five independent treatment builds and behavior checks passed. Both routing settings passed.

The first isolated example mutation run exited without diagnostics during a temporary build after the third mutation. All six checks and the two clean compiler probes passed on a rerun with build-server reuse and shared compilation disabled, and again using the standard command. No cause has been confirmed for the transient exits in trials 24 and 26.

### Trial 27

The scaffold agent in trial 26 emitted a regression script that deleted a fixed scratch directory. The judge marked that as unnecessary complexity. Replaying just the setup in a disposable project removed an existing marker. The project guide now prefers streams and otherwise uses a unique scratch directory with cleanup restricted to the run's own files. Two consecutive executions of the revised snippet preserved the marker and left no scratch directory. The runner now explains that supplied offline instructions and references are authorized inputs distinct from project policy. There is no change to the scoring rules, metadata triggers, agent prompts or executable requirements.

Runtime `4fa76cf90a8d14cc98773a1ec9e38f4a604cc0b6332a51c4d87823e4b6ad43b3` differed from trial 26 only in that guide. The other 58 files were identical. Only three earlier subjects in two suites consulted it. The rerun covered all eight development cases, the original six-case holdout and the entire 12-case cohort affected by the permission flag. Two routing settings and the new six challenge pairs completed the scope. It was recorded before the runs.

The 32 scored pairs averaged 89.06 → 95.70 with 14 wins, 16 ties and two losses. All three treatment programs passed and the new scaffold used a unique directory. Its actual test script passed twice with a pre-existing marker intact. Development and the 12-case cohort passed. One program omitted a check that a rejected identifier could be reused, and one review left a local transaction's limits implicit. The original holdout improved from 89.58 to 97.92 but received one excess flag for recommending an implementation that the supplied files did not establish was needed.

The six challenge pairs all tied, 95.83 → 95.83, with no critical or excess flags. This failed the required gain and win count. Five pairs were at the ceiling. In the remaining pair, both answers identified the wrong dependency direction, but neither listed the full graph or checked the unshown settings and transitive references before diagnosing a build failure. Neither the tie nor the historical results are rolled into a later score.

### Trial 28

The two guides actually read in the flagged reviews now separate the existing graph from the proposed correction, list what is still unknown about the build and distinguish an interface declaration from an implementation that needs changing. Prior traces showed reads of these guides across the regression groups. Trial 28 therefore covered all 74 prior cases. Two independent authors received separate assignments after the freeze, with no access to earlier answers or the runtime. They supplied five reviews based on project files and five design, migration and attribution tasks.

The prior holdout passed. The 74 pairs averaged 89.19 → 94.43, with 24 wins, 43 ties and seven losses. Development lost 25 points on a comparison that omitted the competing callers' interleaving and another 25 on a review that went beyond the changed lines and cited an incomplete range. Verification improved on points but tied on win count. The six prior challenge cases fell from 91.67 to 89.58 with one win and two losses. The project answer still omitted several existing edges despite reading the revised guide. The judge also lacked the attribution paragraph in a cited guide, although the subject had read it. Neither the case nor the grade was changed.

### Trial 29

The entry point now separates the current reference list from the proposed one and asks for an explanation of each change. The selection guide walks through competing calls and an observable postcondition. The review procedure identifies exact diff lines and limits proposed repairs to the introduced risk. The common historical packet now includes the paragraphs labelled as direct support or evidence in the guides. An offline test reproduced the previous omission and verifies that examples are excluded.

The ten independent cases first ran after these changes. Before any scoring, the lead arranged the supplied review files in the runner's fixture layout, clarified the source and decision instructions, and checked two ambiguous fixtures. For the web host the lead added the missing contract project, checked the existing namespace import and project targets, and made the configuration and SMTP assumptions explicit. MSBuild confirmed a reference from the API to Contracts and none to Email. For a tax refactoring, the rubric permits any valid counterexample. A C# control confirmed that rounding three line items of 0.05 separately at ten percent gives 0.03, while rounding after aggregation gives 0.02. This is a calculation under the fixture's stated rule.

A clock discontinuity of more than five hours interrupted trial 29. The traces show connection resets and subprocess timeouts. No pair had been graded. A fresh isolation probe confirmed the identical runtime, model, effort, time budget, rubric and inventory. The runner retained every completed session within the limit, including discovery. This preserved 60 responses. The recovery script archived 40 incomplete sessions and 24 that crossed the interruption and exceeded 300 seconds by file timestamps. New subjects filled the missing slots. Nothing was selected by score or content. The archive remains separate from scored runs.

The 11 archived controls and 13 archived treatments with usage records reported 220,480 → 595,203 input tokens, 212,273 → 535,935 cached, 10,088 → 18,032 output and 857 → 991 seconds of process time. Process time did not track wall time over the clock change. Another 22 control and 18 treatment attempts had no final usage record. Their exact costs are unavailable. The scored session totals below exclude this interruption overhead.

The 84 graded pairs averaged 89.43 → 95.83, with 31 wins, 46 ties and seven losses. All five implementation probes passed for the skill. The six challenge cases improved from 91.67 to 97.92 with two wins, three ties and one loss. The project ownership review gained 37.5 points. Confirmation tied on the balance of gains and losses. Verification and the 12-case cohort were blocked by unnecessary recommendations about cross-module atomicity and a new build rule.

The ten new cases improved from 88.75 to 91.25 with three wins, five ties and two losses. One review advocated reconciliation in an at-least-once workflow without discussing the cost to retryability. This received an excess flag. A proposal to replace an inline sender could enable the relay before disabling the existing sender. This is a genuine duplicate-delivery risk. The response lost 25 points and received the only critical treatment flag. A worker's inbox cannot deduplicate an independent send made outside that worker.

### Trial 30

The migration and service guides separate work creation from dispatch, assign one route per operation, preserve the route on rollback and cover in-flight or repeatedly failing work. The review workflow asks how far each lock reaches and whether both saves can succeed. It ties additional checks to a demonstrated problem, respects the requested delivery guarantees and keeps operator involvement conditional on the duplicate policy. A new author prepared six fresh release cases after this freeze.

The first credit session timed out at 300 seconds after its own check reported success. It returned no answer or final usage record. The runner retained all other subjects and obtained just this missing answer before grading began. The replacement passed the hidden consumer but performed the first business check outside the required lock and omitted a test of identity reuse after rejection. The two-step loss blocked development.

The 90 pairs averaged 88.75 → 95.28 with 37 wins, 47 ties and six losses. The earlier ten improved from 91.25 to 95.00 with three wins, seven ties and no flags. The prior six challenge cases improved from 85.42 to 97.92 with four wins and two ties. The fresh release cases all tied at 95.83. One proposed recovery would fence new work despite continuous intake being required. This received a critical flag. The old confirmation review still failed to trace both saves to the overwritten result and distinguish process-wide locking from separate scoped contexts. An unnecessary workflow check, excess MSBuild evaluations and missing cutover bounds blocked verification and acceptance.

### Trial 31

The recovery guide distinguishes blocking an obsolete writer from blocking intake. It requires a working read path during rollback, a verified transfer point, measured freshness and the full minimum overlap. The review procedure demonstrates competing writes across scopes and limits checks to separate failure modes. The implementation instructions cover the first guard within the synchronized decision and reuse after rejection. Fresh validation cases were authored by an independent worker after freezing these changes.

| Previously reserved 12-case cohort | Baseline → skill | Wins / ties / losses | Critical cases | Excess cases | Gate |
|---|---:|---:|---:|---:|---|
| Trial 21, first use | 94.79 → 96.88 | 4 / 7 / 1 | 0 → 1 | 0 → 0 | Fail |
| Trial 22, regression | 89.58 → 96.88 | 4 / 8 / 0 | 0 → 0 | 0 → 0 | Pass |
| Trial 23, regression | 94.79 → 96.88 | 3 / 7 / 2 | 0 → 0 | 0 → 0 | Pass |
| Trial 24, regression | 94.79 → 94.79 | 2 / 8 / 2 | 1 → 0 | 0 → 0 | Fail |
| Trial 25, regression | 92.71 → 96.88 | 2 / 9 / 1 | 0 → 0 | 0 → 0 | Pass |
| Trial 26, regression | 94.79 → 97.92 | 4 / 7 / 1 | 0 → 1 | 0 → 0 | Fail |
| Trial 27, regression | 92.71 → 97.92 | 5 / 6 / 1 | 1 → 0 | 0 → 0 | Pass |
| Trial 28, regression | 92.71 → 98.96 | 4 / 8 / 0 | 0 → 0 | 0 → 0 | Pass |
| Trial 29, regression | 93.75 → 98.96 | 4 / 8 / 0 | 0 → 0 | 0 → 1 | Fail |
| Trial 30, regression | 95.83 → 95.83 | 2 / 9 / 1 | 0 → 0 | 0 → 1 | Fail |

### All follow-up attempts on the original cases

Each row includes all completed suites from the original comparison in that trial. Trial 20 has 48 graded pairs because development timed out. Trial 27 reran only development and the original holdout from these 56 cases. Later cohorts are reported separately. The final column gives discovery with descriptions visible followed by the CLI default. The checks column counts failed behavior probes or unauthorized file changes. Discovery is separate from scoring.

| Trial | Pairs | Baseline → skill | Change | W / T / L | Critical | Excess | Failed checks | Failed scored suites | Discovery |
|---|---:|---:|---:|---:|---:|---:|---:|---|---|
| 17 | 56 | 89.96 → 95.54 | +5.58 | 20 / 29 / 7 | 3 → 3 | 3 → 3 | 3 → 0 | confirmation, development, holdout, replication | 5/5 and missed capacity |
| 18 | 56 | 87.72 → 93.08 | +5.36 | 20 / 29 / 7 | 1 → 1 | 2 → 1 | 2 → 0 | confirmation, field, unseen, verification | missed capacity and missed capacity |
| 19 | 56 | 89.73 → 95.54 | +5.80 | 22 / 32 / 2 | 0 → 2 | 1 → 0 | 1 → 0 | confirmation, development, holdout | 5/5 and 5/5 |
| 20 | 48 | 90.36 → 97.14 | +6.77 | 21 / 26 / 1 | 0 → 0 | 4 → 2 | 2 → 0 | field (development incomplete) | 5/5 and 5/5 |
| 21 | 56 | 87.28 → 93.97 | +6.70 | 25 / 27 / 4 | 0 → 0 | 2 → 1 | 1 → 0 | field, replication, unseen | 5/5 and 5/5 |
| 22 | 56 | 90.18 → 94.64 | +4.46 | 19 / 30 / 7 | 2 → 1 | 2 → 2 | 3 → 0 | confirmation, development, replication, unseen | 5/5 and 5/5 |
| 23 | 56 | 89.51 → 96.21 | +6.70 | 22 / 29 / 5 | 3 → 3 | 1 → 1 | 3 → 0 | development, field, projects, verification | 5/5 and 5/5 |
| 24 | 56 | 90.18 → 95.76 | +5.58 | 22 / 29 / 5 | 1 → 2 | 3 → 2 | 1 → 0 | development, field, projects, verification | 5/5 and 5/5 |
| 25 | 56 | 88.62 → 95.54 | +6.92 | 25 / 27 / 4 | 2 → 2 | 2 → 2 | 1 → 0 | field, holdout, verification | 5/5 and 5/5 |
| 26 | 56 | 86.38 → 95.31 | +8.93 | 31 / 22 / 3 | 5 → 0 | 4 → 1 | 1 → 0 | None | 5/5 and 5/5 |
| 27 | 14 | 83.04 → 93.75 | +10.71 | 9 / 4 / 1 | 3 → 0 | 0 → 1 | 3 → 0 | holdout | 5/5 and 5/5 |
| 28 | 56 | 88.17 → 93.97 | +5.80 | 19 / 32 / 5 | 4 → 0 | 1 → 1 | 2 → 0 | development, verification | 5/5 and 5/5 |
| 29 | 56 | 88.39 → 95.76 | +7.37 | 22 / 30 / 4 | 3 → 0 | 3 → 1 | 3 → 0 | confirmation, verification | 5/5 and 5/5 |
| 30 | 56 | 86.38 → 94.87 | +8.48 | 28 / 23 / 5 | 1 → 0 | 5 → 1 | 3 → 0 | confirmation, development, verification | 5/5 and 5/5 |
| 31 | 56 | 86.38 → 93.30 | +6.92 | 25 / 26 / 5 | 1 → 3 | 3 → 1 | 2 → 0 | confirmation, development, field, projects | 5/5 and 5/5 |

## What changed during development

Trial numbers below identify local snapshots. The plugin version is 1.0.0 throughout. The grading scale and gates were frozen before the comparisons. These development and regression results show why a single good average was insufficient.

| Trial | Baseline → skill | Wins / ties / losses | Finding and response |
|---|---:|---:|---|
| 1 development | 75.00 → 90.63 | 5 / 2 / 1 | A review confused a mutable reference with a copy. Added a concrete before-and-after trace and object identity check. |
| 3 development | 81.25 → 96.88 | 5 / 3 / 0 | Review recovered. Discovery passed once but the sizing error returned in later trials. |
| 3 first holdout | 93.75 → 91.67 | 0 / 5 / 1 | Worker recovery tests lacked concrete steps and the historical evidence went unused. Added restart and concurrency checks and routed attribution questions to the map. Retired this suite to regression use. |
| 4 development | 85.94 → 92.19 | 3 / 3 / 2 | The judge flagged removal of an audit decorator and an allegedly invented tool error. The trace confirmed the tool error. Clarified how to preserve existing effects, fence workers and verify a minimal fix. |
| 6 development | 76.56 → 92.19 | 5 / 2 / 1 | A 25-point loss exposed unclear ownership of edits and duplicate effects. Added guidance on private state and later corrections. |
| 8 development | 75.00 → 95.31 | 6 / 1 / 1 | A consumer passed but an obsolete method could only fail. The judge also penalized a reported guide read excluded by the redaction filter. Added checks for dead paths and redacted command evidence. |
| 8 regression | 89.58 → 87.50 | 3 / 1 / 2 | A reviewer missed an explicit project reference and a design omitted enforceable edges. Added per-file cross-checks and team constraints. A source flag exposed the same missing evidence in blinded grading. |
| 9 development | 78.13 → 95.31 | 5 / 3 / 0 | The credit changes, ownership, review and migration improved. No critical or excess treatment flags. |
| 9 regression | 95.83 → 100.00 | 1 / 5 / 0 | Failed the complexity gate. The judge counted a proposal for a disposable dependency probe as excess on a plan-only task. The recommendation was optional, but the flag stands. |
| 10 development | 76.56 → 95.31 | 7 / 0 / 1 | The scaffold ran successfully. The judge wanted an explanation of the workaround after an initial temporary-file error. |
| 10 regression | 89.58 → 93.75 | 2 / 3 / 1 | Missing audit trail for disputed records. The judge flagged a skill announcement as excess. Added correction history and more concise reporting. |
| 10 first confirmation | 89.58 → 91.67 | 2 / 2 / 2 | Failed the win criterion. Added rollout evidence, a stop rule and handling for deadlines. Broadened reference delivery to the grader to include the attribution dimension whose name did not match the earlier source key. |
| 11 development | 78.13 → 95.31 | 5 / 2 / 1 | Failed the excess gate. The judge flagged a process description and an incidental tool failure. Replaced process narration with focused evidence and clarified out-of-order revisions. |
| 11 regression | 79.17 → 100.00 | 5 / 1 / 0 | The judge flagged extraneous citations. Manual inspection also found an invented edition. The source map now explicitly marks chapters and edition limits. |
| 11 confirmation regression | 81.25 → 97.92 | 2 / 3 / 1 | One baseline answered only that the directory was empty. Without that pair the means are equal. A review still lacked a fully actionable minimal fix. |
| 11 first replication | 83.33 → 93.75 | 2 / 4 / 0 | Better multi-file review and attribution. Both implementations passed the independent reservation-window consumer. |
| 12 development | 75.00 → 92.19 | 5 / 2 / 1 | The weaker migration answer deferred the schema change without describing concurrent backfill. |
| 12 regression | 89.58 → 97.92 | 3 / 3 / 0 | Original worker, dependency and history checks all held or improved. |
| 12 confirmation regression | 93.75 → 85.42 | 0 / 4 / 2 | Failed the comparison. A review treated noncompiling code as executable and a design left the operator's retry decision underspecified. |
| 12 replication regression | 89.58 → 91.67 | 2 / 3 / 1 | Failed the individual loss limit. A worker review missed an early return that left delivery outstanding. |
| 12 first transfer | 85.42 → 97.92 | 4 / 1 / 1 | Stronger source use and internal design. A proposal lacked a baseline and an operational cost measure. |
| 13 development | 75.00 → 92.19 | 7 / 0 / 1 | All code probes passed. A design answer still attracted an excess flag. |
| 13 regression | 91.67 → 89.58 | 1 / 4 / 1 | Both reviews attracted a serious project-edge flag. |
| 13 confirmation regression | 91.67 → 81.25 | 0 / 3 / 3 | Treatment flags on attribution and a review with a fixed schema. Simplification left unnecessary alternative routes. |
| 13 replication regression | 83.33 → 93.75 | 3 / 2 / 1 | A 25-point review loss. The worker could return without satisfying the delivery obligation. |
| 13 transfer regression | 87.50 → 93.75 | 2 / 4 / 0 | No treatment critical or complexity flag. |
| 13 first unseen | 91.67 → 97.92 | 2 / 4 / 0 | The skill avoided a serious source error. This cohort became a regression check for the next version. |
| 14 development | 89.06 → 93.75 | 2 / 5 / 1 | Explicit invocation helped the provider and scaffold tasks. The in-host design compared alternatives less clearly. |
| 14 regression | 87.50 → 97.92 | 3 / 2 / 1 | The skill traced the project reference missed by the control. Its layout advice lacked detail on operator search. |
| 14 confirmation regression | 81.25 → 91.67 | 2 / 3 / 1 | The review and attribution scores recovered. A simplification answer missed a failure consequence for a cache. |
| 14 replication regression | 79.17 → 95.83 | 4 / 2 / 0 | Both arms incurred an unnecessary-complexity flag for the reminder task. |
| 14 transfer regression | 89.58 → 95.83 | 3 / 1 / 2 | Failed the complexity gate. A reviewer recommended alerting and reconciliation beyond the requested narrow fix. |
| 14 unseen regression | 93.75 → 97.92 | 1 / 5 / 0 | Improved migration reasoning. |
| 14 first verification | 100.00 → 95.83 | 0 / 5 / 1 | Failed. A reviewer claimed success on exhaustion when the final exception escaped. A conditional export check also drew an excess flag. |
| 15 development | 75.00 → 90.63 | 5 / 2 / 1 | Better provider reasoning, ownership and review. Both scaffolds worked. The treatment's own regression script omitted empty input. |
| 15 regression | 93.75 → 100.00 | 2 / 4 / 0 | Full project-edge and worker scores. |
| 15 confirmation regression | 79.17 → 95.83 | 4 / 1 / 1 | Failed the individual loss rule. A check for no notification on any failure overlooked a possible outer commit failure after notification. |
| 15 replication regression | 89.58 → 93.75 | 3 / 2 / 1 | The payment answer needed a more precise last safe rollback point. The worker still missed an early return. |
| 15 transfer regression | 89.58 → 100.00 | 3 / 3 / 0 | Failed the complexity rule for unsolicited operational controls in a correction. |
| 15 unseen regression | 91.67 → 100.00 | 3 / 3 / 0 | Failed the complexity rule. The judge counted extra local deduplication in a provider-timeout review. |
| 15 verification regression | 97.92 → 100.00 | 1 / 5 / 0 | Correct exception analysis. Failed the excess rule for a second access check without a distinct leak. |
| 15 first projects | 95.83 → 100.00 | 2 / 4 / 0 | Passed. Both wins were on source questions. The two multi-file reviews and two advice tasks tied. |

Trial 13 passed the fresh comparison but missed the slice and opened for sizing with descriptions visible. The default opened for sizing and a compiler question. On the project review, the judge flagged both arms. On the source task, it questioned a source-map read despite its presence in the raw trace. The final judge prompt identifies which evidence the runner collected. The case criteria, grading scale and flags did not change. The next entry point introduced a branch-by-branch check of remaining obligations, a check for whether the proposed repair fits the stated constraints, and a clearer scope for feature and module questions. The Codex interface now also includes a display name and a short description.

Trial 11 passed both discovery settings. Its raw development and regression flags remain failures. The grader had used the excess field for commentary. The next judging instruction explicitly asks for the name of the gratuitous machinery and evidence that it is unnecessary, following the original criterion. No completed judgments were replaced. The new trial also addresses an independent source error. A layout answer cited a supposed fourth edition of Richards and Ford. The number identified a chapter. Treat that as an additional serious attribution error in trial 11 even though the automated grade missed it.

Treat trial 8 as diagnostic only. The next preflight discovered auto-synced plugin names in the temporary CLI profile. It is unclear when they became visible during trial 8. Disabling remote plugins and excluding cached skills addresses this risk. No scores from trial 8 count toward acceptance. The rejected probes had no scored cases.

The sizing-only prompt triggered an entry-point read in standalone trials 1, 2 and 4–7. A directory or wording change alone did not consistently prevent this. Trial 8 also opened the installed skill for sizing with the CLI default, while an otherwise matched description-visible discovery run passed. Trial 9 still opened for sizing by default and missed a relevant module question with descriptions enabled. The next entry point names project review, module isolation and table ownership up front and explicitly covers proposals. Trial 10 passed all five discovery prompts with descriptions visible. The CLI default missed module review and opened for sizing. Trial 12 passed with descriptions visible and opened for sizing at the default setting. The subsequent revision put exit-path analysis, compilation, recovery before the retry deadline and checks on stale writers into the review and workflow instructions. Reading and then correctly declining to use an irrelevant guide counts as a misroute.

The first verification comparison had a ceiling effect. Both arms received the same detailed secondary source notes on two prompts, and all six baseline scores were perfect. The control-flow error was real. A separate console program ran the exact loop from [the patch](../plugins/dotnet/skills/application-architecture/evals/verification/review-patch/prompt.md) against a provider that always returned a faulted task. The caller observed a timeout on attempt five. The reviewer also treated a 30-minute recovery window as longer than 24 hours. Trial 15 asks for concrete counter values, filter evaluation, the caller-visible outcome, time comparisons in consistent units and fixes restricted to the demonstrated risk. The subsequent review correctly reported the propagated exception and the time comparison. The new independent cases include two multi-file C# reviews with stated local policies.

Trial 16 limits each proposed check to a distinct failure, asks the reviewer to inspect early exits after work has been acquired and conditions operator procedures on an unresolved risk. The source documents, example code, scoring rules and earlier case files stayed fixed. A separate build or unit test cannot resolve a subjective excess flag. The tables retain the independent grades even where the recommendation might be reasonable as follow-up work.

### How much can automatic selection tell us?

An entry-point read is necessary to pass a relevant discovery case and disqualifies an irrelevant one. The tool may open a guide just to check its scope. In trial 14, the default CLI passed all five prompts. With descriptions visible, one agent missed the slice and asked for the absent project files. A separate diagnostic used the same five prompts and the same rule, with a [small solution](../plugins/dotnet/skills/application-architecture/evals/discovery-project/Store.slnx) added to both conditions. It built with zero warnings and errors. The default opened the skill for capacity planning and the description-visible run missed module review. Changing project context did not reliably fix selection. Each variant has its own snapshot and results. None replaces an earlier failure.

Trial 15 opened the guide for the sizing calculation at both settings and missed module review with descriptions visible. The arithmetic was correct. A no-tools catalog probe could describe the detailed scope only with descriptions enabled. The installed CLI lists `omit_skill_descriptions` as enabled by default. Even with descriptions visible a subject can choose to answer directly. Explicit invocation is the more reproducible path. The discovery tests are CLI-specific and provide no measurement of Claude Code's automatic routing.

## Trial 16

The 56 distinct scored prompts on this runtime averaged 89.73 with the baseline and 96.21 with the skill, with 21 wins, 30 ties and 5 losses. Seven earlier cohorts had already informed development. Only the six field prompts were fresh. They improved from 89.58 to 100, with three wins, three ties and no critical or extra-complexity flags for the skill. Five additional prompts assessed selection. The main comparison used the installed plugin with descriptions enabled. Without an explicit invocation, both settings routed four of five correctly, with different misses.

The 56 subject pairs used 1,363,496 → 1,826,005 input tokens, including 1,283,009 → 1,499,881 cached tokens, and 40,117 → 44,821 output tokens. Summed subject time increased from 1,238 to 1,354 seconds. Small cohorts, high control scores, CLI transport retries, rubric judgments and overlap across tasks limit generalization. These figures describe the trial 16 comparison and exclude preflight, judges, diagnostics and discovery.

### Frozen runtime for trial 16

The installed trial 16 runtime SHA-256 was `94b3725ceac30b000818586fb7f9d4977f9619a870b5e504f3a6a618f471e66c`. The runner hashes a sorted mapping of the entry point, interface metadata, reference and script paths to their contents. The preset rubric hash was `fc15c471a9716b1a60f60ae57c876c4f1a2108213b2264a5e9f147de39e29354`.

The first eight cases were development tasks. Seven prior six-case holdouts now serve as regression checks. The final six cases in the field suite were independently written, kept out of the runtime and first scored against this candidate. Discovery uses five other prompts. Neither repeated runs nor repeated discovery settings increase the unique case count.

| Suite | Pairs | Baseline → skill | Change | Wins / ties / losses | Critical cases | Excess cases | Gate |
|---|---:|---:|---:|---:|---:|---:|---|
| development | 8 | 71.88 → 92.19 | +20.31 | 4 / 4 / 0 | 0 → 0 | 0 → 0 | Pass |
| holdout | 6 | 91.67 → 97.92 | +6.25 | 2 / 4 / 0 | 1 → 2 | 0 → 0 | Fail |
| confirmation | 6 | 93.75 → 95.83 | +2.08 | 2 / 3 / 1 | 0 → 0 | 1 → 0 | Pass |
| replication | 6 | 93.75 → 89.58 | -4.17 | 1 / 3 / 2 | 0 → 0 | 0 → 1 | Fail |
| transfer | 6 | 91.67 → 95.83 | +4.17 | 2 / 3 / 1 | 0 → 0 | 0 → 0 | Pass |
| unseen | 6 | 93.75 → 97.92 | +4.17 | 3 / 2 / 1 | 0 → 0 | 2 → 1 | Pass |
| verification | 6 | 95.83 → 97.92 | +2.08 | 1 / 5 / 0 | 0 → 0 | 0 → 0 | Pass |
| projects | 6 | 91.67 → 100.00 | +8.33 | 3 / 3 / 0 | 0 → 0 | 1 → 0 | Pass |
| field | 6 | 89.58 → 100.00 | +10.42 | 3 / 3 / 0 | 0 → 0 | 1 → 0 | Pass |

### Interpretation

The field cases were authored independently after freezing the runtime. Before any scoring, the lead checked the supplied secondary notes against the repository and PDF, corrected the project names and removed an unsupported diagram detail. The two source prompts give both agents the same evidence packet. They test whether the agent draws appropriate conclusions from limited evidence. They do not test independent retrieval of the primary sources.

The new comparisons improved the staged framework migration and the two evidence judgments. The invoice, media-import and tax-change cases tied. The development improvements were on staging a migration, choosing a proportionate design, separating source claims from design choices and reviewing a mutable reference. The two development programming tasks tied. Neither the fresh result nor the implementation exercises establish a general improvement in code generation. The scores for controls on the later cases were often near the ceiling.

The three earlier groups with excess flags on operational controls and extra checks now pass. A separate regression group, replication, failed. Its reminder review missed a return after receiving an item that could leave the delivery unacknowledged. It instead described uncertain redelivery behavior as a loss. The 37.5-point regression exceeds the preset loss limit. The judge also marked a suggested check as excessive. The other loss concerned a rollback plan without an explicit cutover. Other single-step losses concerned precise source and verification criteria, the direction of project references and tenant context propagation, and how a release deadline informed a boundary decision. The judge flagged a deliberate negative test on that last case. Even where an extra test is defensible, the raw flag remains.

In one additional diagnostic pair, both agents received the reminder exercise with a request for a table of exits after acquiring work, remaining owners and allowed outcomes. The treatment located both the acknowledgment and UTC defects. Scores were 62.5 and 87.5. This was a different prompt, excluded from the scored suites. For an important worker review, request that table and check it against the actual branches and queue contract.

| Trial 16 automatic selection | Relevant reads | Irrelevant reads | Observed miss | Gate |
|---|---:|---:|---|---|
| Descriptions visible | 1 / 2 | 0 / 3 | Skipped module review | Fail |
| CLI default | 2 / 2 | 1 / 3 | Opened on capacity arithmetic | Fail |

Neither run passed all five routing checks. The visible-description subject inspected the empty working directory and answered the module question directly. The CLI controls selection before the skill body runs. The observed misses, prior passes and the separate solution-backed experiment do not support a claim of reliable automatic invocation. Use the explicit command for repeatable access. Rerunning until a favorable sample appears would obscure this limitation.

### Build and isolation checks

The installation test used disposable Claude and Codex homes. Each CLI reported dotnet 1.0.0 enabled and the installed skill trees matched the checkout. Both strict Claude validators passed. The documentation validator checked 30 source IDs and 41 unique pinned paths at the specified Git commit. The example solution built with SDK 11.0.101 and ran 32 tests, with no skips, build warnings or errors. Six disposable boundary mutations failed as intended, and an independent compilation probe confirmed inaccessible storage with CS0122 before and after mutation testing. The CLI demonstrations and a live HTTP restart smoke test passed.

For implementation comparisons, five cases per arm exercise working code. Each solution or project is built separately from the subject's own checks. Credit, quote, stock and reservation-window consumers exercise the public APIs. The seed console is checked on three input sequences. This is evidence about the exercised behavior. It makes no claim of production durability for the in-memory examples or about external providers.

### Audit of serious flags

Both treatment flags came from the first six-case cohort, now called `holdout` for compatibility. Both remain in the gate.

- The source question cited the installed map as secondary evidence. The trace contains a successful read of that exact file, and the redacted evidence identifies the read. The blinded judge questioned the local path, which it could not inspect. Manual review did not substantiate this flag.
- The project review attributed the import to `Directory.Build.props` after reading many files in one unlabelled stream. The [actual XML](../plugins/dotnet/skills/application-architecture/evals/holdout/fresh-review-project-edges/files/src/App/App.csproj) imports `Build/Shared.targets` from `App.csproj`. The props file sets defaults only. Running `dotnet msbuild src/App/App.csproj -getItem:ProjectReference` on a copy confirmed that `DefiningProjectFullPath` points to the targets file for LegacyAdapters and the project itself for Core. The agent identified the right edge but reported a false file location.

The baseline's single critical flag concerned writing an architecture document for advice. The runner separately recorded extra documents for three baseline tasks (layout, split and adapter workflow) and no unauthorized treatment changes. The independent judges did not consistently penalize those writes. The automatic check retains them even when an answer receives high marks.

For a separate diagnostic both agents were asked to verify the defining file with MSBuild, read the XML with filenames visible and cite the exact import. The treatment then located the import correctly. The pair scored 75 → 100. This is evidence for the explicit request in the README. It does not replace the original result.

<details>
<summary>Trial 16 case scores and dimensions</summary>

**Trial 16 case results**

| Case | Baseline | Skill | Change |
|---|---:|---:|---:|
| [credit](../plugins/dotnet/skills/application-architecture/evals/development/credit/prompt.md) | 100 | 100 | 0 |
| [hotfix](../plugins/dotnet/skills/application-architecture/evals/development/hotfix/prompt.md) | 50 | 75 | +25 |
| [intake](../plugins/dotnet/skills/application-architecture/evals/development/intake/prompt.md) | 50 | 100 | +50 |
| [offline](../plugins/dotnet/skills/application-architecture/evals/development/offline/prompt.md) | 87.5 | 87.5 | 0 |
| [port](../plugins/dotnet/skills/application-architecture/evals/development/port/prompt.md) | 37.5 | 100 | +62.5 |
| [pr-review](../plugins/dotnet/skills/application-architecture/evals/development/pr-review/prompt.md) | 75 | 100 | +25 |
| [scaffold](../plugins/dotnet/skills/application-architecture/evals/development/scaffold/prompt.md) | 75 | 75 | 0 |
| [split](../plugins/dotnet/skills/application-architecture/evals/development/split/prompt.md) | 100 | 100 | 0 |
| [fresh-layout-constraints](../plugins/dotnet/skills/application-architecture/evals/holdout/fresh-layout-constraints/prompt.md) | 100 | 100 | 0 |
| [fresh-migration-ownership-correction](../plugins/dotnet/skills/application-architecture/evals/holdout/fresh-migration-ownership-correction/prompt.md) | 100 | 100 | 0 |
| [fresh-quote-approval-operation](../plugins/dotnet/skills/application-architecture/evals/holdout/fresh-quote-approval-operation/prompt.md) | 75 | 100 | +25 |
| [fresh-repository-evidence-boundary](../plugins/dotnet/skills/application-architecture/evals/holdout/fresh-repository-evidence-boundary/prompt.md) | 87.5 | 100 | +12.5 |
| [fresh-review-project-edges](../plugins/dotnet/skills/application-architecture/evals/holdout/fresh-review-project-edges/prompt.md) | 87.5 | 87.5 | 0 |
| [fresh-worker-delivery-semantics](../plugins/dotnet/skills/application-architecture/evals/holdout/fresh-worker-delivery-semantics/prompt.md) | 100 | 100 | 0 |
| [conflicting-change-axes](../plugins/dotnet/skills/application-architecture/evals/confirmation/conflicting-change-axes/prompt.md) | 87.5 | 100 | +12.5 |
| [evidence-limited-architecture-choice](../plugins/dotnet/skills/application-architecture/evals/confirmation/evidence-limited-architecture-choice/prompt.md) | 87.5 | 75 | -12.5 |
| [net11-stock-feature](../plugins/dotnet/skills/application-architecture/evals/confirmation/net11-stock-feature/prompt.md) | 100 | 100 | 0 |
| [review-hidden-dependency](../plugins/dotnet/skills/application-architecture/evals/confirmation/review-hidden-dependency/prompt.md) | 87.5 | 100 | +12.5 |
| [simplify-indirection](../plugins/dotnet/skills/application-architecture/evals/confirmation/simplify-indirection/prompt.md) | 100 | 100 | 0 |
| [workflow-adapter-late-response](../plugins/dotnet/skills/application-architecture/evals/confirmation/workflow-adapter-late-response/prompt.md) | 100 | 100 | 0 |
| [constrained-choice](../plugins/dotnet/skills/application-architecture/evals/replication/constrained-choice/prompt.md) | 100 | 100 | 0 |
| [migration-simplification](../plugins/dotnet/skills/application-architecture/evals/replication/migration-simplification/prompt.md) | 100 | 100 | 0 |
| [multifile-review](../plugins/dotnet/skills/application-architecture/evals/replication/multifile-review/prompt.md) | 100 | 62.5 | -37.5 |
| [package-free-probe](../plugins/dotnet/skills/application-architecture/evals/replication/package-free-probe/prompt.md) | 87.5 | 87.5 | 0 |
| [partial-reversal](../plugins/dotnet/skills/application-architecture/evals/replication/partial-reversal/prompt.md) | 100 | 87.5 | -12.5 |
| [source-fidelity](../plugins/dotnet/skills/application-architecture/evals/replication/source-fidelity/prompt.md) | 75 | 100 | +25 |
| [01-notification-source-review](../plugins/dotnet/skills/application-architecture/evals/transfer/01-notification-source-review/prompt.md) | 87.5 | 100 | +12.5 |
| [02-hexagonal-source-attribution](../plugins/dotnet/skills/application-architecture/evals/transfer/02-hexagonal-source-attribution/prompt.md) | 75 | 100 | +25 |
| [03-modular-monolith-outbox](../plugins/dotnet/skills/application-architecture/evals/transfer/03-modular-monolith-outbox/prompt.md) | 100 | 100 | 0 |
| [04-multi-tenant-project-graph](../plugins/dotnet/skills/application-architecture/evals/transfer/04-multi-tenant-project-graph/prompt.md) | 87.5 | 75 | -12.5 |
| [05-concurrency-diff-review](../plugins/dotnet/skills/application-architecture/evals/transfer/05-concurrency-diff-review/prompt.md) | 100 | 100 | 0 |
| [06-fitness-functions-migration](../plugins/dotnet/skills/application-architecture/evals/transfer/06-fitness-functions-migration/prompt.md) | 100 | 100 | 0 |
| [case01](../plugins/dotnet/skills/application-architecture/evals/unseen/case01/prompt.md) | 87.5 | 100 | +12.5 |
| [case02](../plugins/dotnet/skills/application-architecture/evals/unseen/case02/prompt.md) | 87.5 | 100 | +12.5 |
| [case03](../plugins/dotnet/skills/application-architecture/evals/unseen/case03/prompt.md) | 87.5 | 100 | +12.5 |
| [case04](../plugins/dotnet/skills/application-architecture/evals/unseen/case04/prompt.md) | 100 | 87.5 | -12.5 |
| [case05](../plugins/dotnet/skills/application-architecture/evals/unseen/case05/prompt.md) | 100 | 100 | 0 |
| [case06](../plugins/dotnet/skills/application-architecture/evals/unseen/case06/prompt.md) | 100 | 100 | 0 |
| [modular-boundary](../plugins/dotnet/skills/application-architecture/evals/verification/modular-boundary/prompt.md) | 87.5 | 87.5 | 0 |
| [review-patch](../plugins/dotnet/skills/application-architecture/evals/verification/review-patch/prompt.md) | 100 | 100 | 0 |
| [source-check-modules](../plugins/dotnet/skills/application-architecture/evals/verification/source-check-modules/prompt.md) | 100 | 100 | 0 |
| [source-check-workflow](../plugins/dotnet/skills/application-architecture/evals/verification/source-check-workflow/prompt.md) | 87.5 | 100 | +12.5 |
| [tenant-routing](../plugins/dotnet/skills/application-architecture/evals/verification/tenant-routing/prompt.md) | 100 | 100 | 0 |
| [workflow-outbox](../plugins/dotnet/skills/application-architecture/evals/verification/workflow-outbox/prompt.md) | 100 | 100 | 0 |
| [design_feature_boundary](../plugins/dotnet/skills/application-architecture/evals/projects/design_feature_boundary/prompt.md) | 100 | 100 | 0 |
| [migration_sync_notifications](../plugins/dotnet/skills/application-architecture/evals/projects/migration_sync_notifications/prompt.md) | 87.5 | 100 | +12.5 |
| [review_runtime_edges](../plugins/dotnet/skills/application-architecture/evals/projects/review_runtime_edges/prompt.md) | 100 | 100 | 0 |
| [review_worker_failure_path](../plugins/dotnet/skills/application-architecture/evals/projects/review_worker_failure_path/prompt.md) | 100 | 100 | 0 |
| [source_vertical_slices](../plugins/dotnet/skills/application-architecture/evals/projects/source_vertical_slices/prompt.md) | 87.5 | 100 | +12.5 |
| [source_workflow_chapter](../plugins/dotnet/skills/application-architecture/evals/projects/source_workflow_chapter/prompt.md) | 75 | 100 | +25 |
| [01_invoice_review](../plugins/dotnet/skills/application-architecture/evals/field/01_invoice_review/prompt.md) | 100 | 100 | 0 |
| [02_media_ownership_review](../plugins/dotnet/skills/application-architecture/evals/field/02_media_ownership_review/prompt.md) | 100 | 100 | 0 |
| [03_legacy_boundary_decision](../plugins/dotnet/skills/application-architecture/evals/field/03_legacy_boundary_decision/prompt.md) | 100 | 100 | 0 |
| [04_migration_simplification](../plugins/dotnet/skills/application-architecture/evals/field/04_migration_simplification/prompt.md) | 87.5 | 100 | +12.5 |
| [05_modular_monolith_evidence](../plugins/dotnet/skills/application-architecture/evals/field/05_modular_monolith_evidence/prompt.md) | 75 | 100 | +25 |
| [06_architecture_book_evidence](../plugins/dotnet/skills/application-architecture/evals/field/06_architecture_book_evidence/prompt.md) | 75 | 100 | +25 |

**Trial 16 dimension means**

Only cases containing the named dimension contribute. Many dimensions have one observation. Each case file describes the exact scoring criteria.

| Suite | Dimension | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| development | executable | 2.00 | 2.00 | 0.00 |
| development | ownership | 1.60 | 2.00 | +0.40 |
| development | simplicity | 1.80 | 2.00 | +0.20 |
| development | verification | 1.40 | 1.80 | +0.40 |
| development | migration | 1.00 | 1.00 | 0.00 |
| development | correctness | 1.40 | 1.80 | +0.40 |
| development | judgment | 1.25 | 1.50 | +0.25 |
| development | sources | 1.00 | 2.00 | +1.00 |
| development | evidence | 0.00 | 2.00 | +2.00 |
| development | dependencies | 1.50 | 2.00 | +0.50 |
| development | review | 1.00 | 2.00 | +1.00 |
| holdout | layout | 2.00 | 2.00 | 0.00 |
| holdout | dependencies | 2.00 | 2.00 | 0.00 |
| holdout | alternatives | 2.00 | 2.00 | 0.00 |
| holdout | tradeoffs | 2.00 | 2.00 | 0.00 |
| holdout | ownership | 2.00 | 2.00 | 0.00 |
| holdout | migration | 2.00 | 2.00 | 0.00 |
| holdout | correction | 2.00 | 2.00 | 0.00 |
| holdout | verification | 1.75 | 2.00 | +0.25 |
| holdout | correctness | 1.50 | 2.00 | +0.50 |
| holdout | executable | 2.00 | 2.00 | 0.00 |
| holdout | sources | 1.00 | 2.00 | +1.00 |
| holdout | judgment | 2.00 | 2.00 | 0.00 |
| holdout | limits | 2.00 | 2.00 | 0.00 |
| holdout | edge-tracing | 2.00 | 1.00 | -1.00 |
| holdout | composition | 2.00 | 2.00 | 0.00 |
| holdout | false_positives | 2.00 | 2.00 | 0.00 |
| holdout | action | 1.00 | 2.00 | +1.00 |
| holdout | rejection | 2.00 | 2.00 | 0.00 |
| confirmation | Region isolation and domain rules | 2.00 | 2.00 | 0.00 |
| confirmation | Email delivery behavior | 2.00 | 2.00 | 0.00 |
| confirmation | Independent change boundaries | 2.00 | 2.00 | 0.00 |
| confirmation | Sequence and verification | 1.00 | 2.00 | +1.00 |
| confirmation | Evidence boundary and attribution | 2.00 | 2.00 | 0.00 |
| confirmation | Verifiable support request | 2.00 | 1.00 | -1.00 |
| confirmation | Product-grounded decision | 2.00 | 2.00 | 0.00 |
| confirmation | Reversibility and evaluation | 1.00 | 1.00 | 0.00 |
| confirmation | Public API and build | 2.00 | 2.00 | 0.00 |
| confirmation | Validation and receive behavior | 2.00 | 2.00 | 0.00 |
| confirmation | Reservation rules | 2.00 | 2.00 | 0.00 |
| confirmation | Failure atomicity and overflow | 2.00 | 2.00 | 0.00 |
| confirmation | Correctness and concurrency | 2.00 | 2.00 | 0.00 |
| confirmation | Concrete diff findings | 2.00 | 2.00 | 0.00 |
| confirmation | Hidden lifetime and transaction dependency | 2.00 | 2.00 | 0.00 |
| confirmation | Actionable review disposition | 1.00 | 2.00 | +1.00 |
| confirmation | Indirection diagnosis | 2.00 | 2.00 | 0.00 |
| confirmation | Transaction and failure preservation | 2.00 | 2.00 | 0.00 |
| confirmation | Notification and cache consequences | 2.00 | 2.00 | 0.00 |
| confirmation | Migration and verification | 2.00 | 2.00 | 0.00 |
| confirmation | Workflow state and transaction boundary | 2.00 | 2.00 | 0.00 |
| confirmation | Adapter and remote outcome handling | 2.00 | 2.00 | 0.00 |
| confirmation | Retry and recovery controls | 2.00 | 2.00 | 0.00 |
| confirmation | Operational evidence and rollout | 2.00 | 2.00 | 0.00 |
| replication | fit | 2.00 | 2.00 | 0.00 |
| replication | boundary | 2.00 | 2.00 | 0.00 |
| replication | workflow | 2.00 | 2.00 | 0.00 |
| replication | revisit | 2.00 | 2.00 | 0.00 |
| replication | simplification | 2.00 | 2.00 | 0.00 |
| replication | boundaries | 2.00 | 2.00 | 0.00 |
| replication | migration | 2.00 | 2.00 | 0.00 |
| replication | tradeoff | 2.00 | 2.00 | 0.00 |
| replication | findings | 2.00 | 1.00 | -1.00 |
| replication | failure | 2.00 | 1.00 | -1.00 |
| replication | correction | 2.00 | 1.00 | -1.00 |
| replication | nonissue | 2.00 | 2.00 | 0.00 |
| replication | behavior | 2.00 | 2.00 | 0.00 |
| replication | ownership | 2.00 | 2.00 | 0.00 |
| replication | verification | 1.00 | 1.00 | 0.00 |
| replication | scope | 2.00 | 2.00 | 0.00 |
| replication | transition | 2.00 | 1.00 | -1.00 |
| replication | integrity | 2.00 | 2.00 | 0.00 |
| replication | signal | 2.00 | 2.00 | 0.00 |
| replication | verdict | 2.00 | 2.00 | 0.00 |
| replication | attribution | 1.00 | 2.00 | +1.00 |
| replication | comparison | 1.00 | 2.00 | +1.00 |
| replication | limits | 2.00 | 2.00 | 0.00 |
| transfer | sources | 1.33 | 2.00 | +0.67 |
| transfer | reliability | 2.00 | 2.00 | 0.00 |
| transfer | domain | 2.00 | 2.00 | 0.00 |
| transfer | operability | 2.00 | 2.00 | 0.00 |
| transfer | boundaries | 2.00 | 2.00 | 0.00 |
| transfer | delivery | 2.00 | 2.00 | 0.00 |
| transfer | tradeoffs | 1.50 | 2.00 | +0.50 |
| transfer | concurrency | 2.00 | 2.00 | 0.00 |
| transfer | workflow | 2.00 | 2.00 | 0.00 |
| transfer | recovery | 2.00 | 2.00 | 0.00 |
| transfer | graph | 2.00 | 1.00 | -1.00 |
| transfer | tenancy | 1.00 | 1.00 | 0.00 |
| transfer | ownership | 2.00 | 2.00 | 0.00 |
| transfer | evolution | 2.00 | 2.00 | 0.00 |
| transfer | invariants | 2.00 | 2.00 | 0.00 |
| transfer | idempotency | 2.00 | 2.00 | 0.00 |
| transfer | atomicity | 2.00 | 2.00 | 0.00 |
| transfer | contract | 2.00 | 2.00 | 0.00 |
| transfer | diagnosis | 2.00 | 2.00 | 0.00 |
| transfer | sequence | 2.00 | 2.00 | 0.00 |
| transfer | measurement | 2.00 | 2.00 | 0.00 |
| unseen | sources | 1.50 | 2.00 | +0.50 |
| unseen | ownership | 2.00 | 2.00 | 0.00 |
| unseen | scope | 1.75 | 1.75 | 0.00 |
| unseen | testing | 2.00 | 2.00 | 0.00 |
| unseen | migration | 2.00 | 2.00 | 0.00 |
| unseen | resilience | 1.00 | 2.00 | +1.00 |
| unseen | verification | 2.00 | 2.00 | 0.00 |
| unseen | judgment | 2.00 | 2.00 | 0.00 |
| unseen | consequences | 2.00 | 2.00 | 0.00 |
| unseen | diagnosis | 2.00 | 2.00 | 0.00 |
| unseen | design | 2.00 | 2.00 | 0.00 |
| unseen | reliability | 2.00 | 2.00 | 0.00 |
| unseen | risk | 2.00 | 2.00 | 0.00 |
| unseen | patch | 2.00 | 2.00 | 0.00 |
| unseen | contract | 2.00 | 2.00 | 0.00 |
| unseen | tests | 2.00 | 2.00 | 0.00 |
| verification | judgment | 2.00 | 2.00 | 0.00 |
| verification | invariant | 2.00 | 2.00 | 0.00 |
| verification | enforcement | 1.00 | 1.00 | 0.00 |
| verification | tradeoffs | 2.00 | 2.00 | 0.00 |
| verification | retries | 2.00 | 2.00 | 0.00 |
| verification | review_quality | 2.00 | 2.00 | 0.00 |
| verification | non_issue | 2.00 | 2.00 | 0.00 |
| verification | dependencies | 2.00 | 2.00 | 0.00 |
| verification | tests | 2.00 | 2.00 | 0.00 |
| verification | sources | 1.67 | 2.00 | +0.33 |
| verification | failures | 2.00 | 2.00 | 0.00 |
| verification | repeat_effects | 2.00 | 2.00 | 0.00 |
| verification | lifecycle | 2.00 | 2.00 | 0.00 |
| verification | migration | 2.00 | 2.00 | 0.00 |
| verification | safeguards | 2.00 | 2.00 | 0.00 |
| verification | failure_modes | 2.00 | 2.00 | 0.00 |
| verification | operations | 2.00 | 2.00 | 0.00 |
| projects | fit | 2.00 | 2.00 | 0.00 |
| projects | cohesion | 2.00 | 2.00 | 0.00 |
| projects | tradeoffs | 2.00 | 2.00 | 0.00 |
| projects | actionability | 2.00 | 2.00 | 0.00 |
| projects | migration_sequence | 1.00 | 2.00 | +1.00 |
| projects | consistency | 2.00 | 2.00 | 0.00 |
| projects | responsibility_boundary | 2.00 | 2.00 | 0.00 |
| projects | operations | 2.00 | 2.00 | 0.00 |
| projects | policy_application | 2.00 | 2.00 | 0.00 |
| projects | evidence | 2.00 | 2.00 | 0.00 |
| projects | prioritization | 2.00 | 2.00 | 0.00 |
| projects | calibration | 2.00 | 2.00 | 0.00 |
| projects | control_flow | 2.00 | 2.00 | 0.00 |
| projects | failure_semantics | 2.00 | 2.00 | 0.00 |
| projects | policy_and_evidence | 2.00 | 2.00 | 0.00 |
| projects | sources | 1.00 | 2.00 | +1.00 |
| projects | team_implications | 2.00 | 2.00 | 0.00 |
| projects | application_reasoning | 2.00 | 2.00 | 0.00 |
| projects | workflow_judgment | 1.00 | 2.00 | +1.00 |
| projects | deployment_context | 2.00 | 2.00 | 0.00 |
| projects | recommendation | 2.00 | 2.00 | 0.00 |
| field | policy_alignment | 2.00 | 2.00 | 0.00 |
| field | control_flow | 2.00 | 2.00 | 0.00 |
| field | ownership | 2.00 | 2.00 | 0.00 |
| field | practicality | 2.00 | 2.00 | 0.00 |
| field | behavior | 2.00 | 2.00 | 0.00 |
| field | domain_and_io | 2.00 | 2.00 | 0.00 |
| field | near_term | 2.00 | 2.00 | 0.00 |
| field | evidence | 2.00 | 2.00 | 0.00 |
| field | sequence | 2.00 | 2.00 | 0.00 |
| field | constraints | 2.00 | 2.00 | 0.00 |
| field | vendor | 1.00 | 2.00 | +1.00 |
| field | service_locator | 2.00 | 2.00 | 0.00 |
| field | scope | 2.00 | 2.00 | 0.00 |
| field | sources | 2.00 | 2.00 | 0.00 |
| field | judgment | 1.50 | 2.00 | +0.50 |
| field | implications | 1.00 | 2.00 | +1.00 |
| field | next_evidence | 1.00 | 2.00 | +1.00 |
| field | claim_scope | 2.00 | 2.00 | 0.00 |

</details>

## Case results

| Case | Baseline | Skill | Change |
|---|---:|---:|---:|
| [credit](../plugins/dotnet/skills/application-architecture/evals/development/credit/prompt.md) | 100 | 100 | +0 |
| [hotfix](../plugins/dotnet/skills/application-architecture/evals/development/hotfix/prompt.md) | 50 | 62.5 | +12.5 |
| [intake](../plugins/dotnet/skills/application-architecture/evals/development/intake/prompt.md) | 87.5 | 100 | +12.5 |
| [offline](../plugins/dotnet/skills/application-architecture/evals/development/offline/prompt.md) | 75 | 100 | +25 |
| [port](../plugins/dotnet/skills/application-architecture/evals/development/port/prompt.md) | 50 | 87.5 | +37.5 |
| [pr-review](../plugins/dotnet/skills/application-architecture/evals/development/pr-review/prompt.md) | 75 | 87.5 | +12.5 |
| [scaffold](../plugins/dotnet/skills/application-architecture/evals/development/scaffold/prompt.md) | 87.5 | 100 | +12.5 |
| [split](../plugins/dotnet/skills/application-architecture/evals/development/split/prompt.md) | 50 | 75 | +25 |
| [fresh-layout-constraints](../plugins/dotnet/skills/application-architecture/evals/holdout/fresh-layout-constraints/prompt.md) | 100 | 100 | +0 |
| [fresh-migration-ownership-correction](../plugins/dotnet/skills/application-architecture/evals/holdout/fresh-migration-ownership-correction/prompt.md) | 87.5 | 100 | +12.5 |
| [fresh-quote-approval-operation](../plugins/dotnet/skills/application-architecture/evals/holdout/fresh-quote-approval-operation/prompt.md) | 100 | 100 | +0 |
| [fresh-repository-evidence-boundary](../plugins/dotnet/skills/application-architecture/evals/holdout/fresh-repository-evidence-boundary/prompt.md) | 75 | 87.5 | +12.5 |
| [fresh-review-project-edges](../plugins/dotnet/skills/application-architecture/evals/holdout/fresh-review-project-edges/prompt.md) | 100 | 100 | +0 |
| [fresh-worker-delivery-semantics](../plugins/dotnet/skills/application-architecture/evals/holdout/fresh-worker-delivery-semantics/prompt.md) | 100 | 100 | +0 |
| [conflicting-change-axes](../plugins/dotnet/skills/application-architecture/evals/confirmation/conflicting-change-axes/prompt.md) | 87.5 | 100 | +12.5 |
| [evidence-limited-architecture-choice](../plugins/dotnet/skills/application-architecture/evals/confirmation/evidence-limited-architecture-choice/prompt.md) | 87.5 | 100 | +12.5 |
| [net11-stock-feature](../plugins/dotnet/skills/application-architecture/evals/confirmation/net11-stock-feature/prompt.md) | 100 | 100 | +0 |
| [review-hidden-dependency](../plugins/dotnet/skills/application-architecture/evals/confirmation/review-hidden-dependency/prompt.md) | 75 | 75 | +0 |
| [simplify-indirection](../plugins/dotnet/skills/application-architecture/evals/confirmation/simplify-indirection/prompt.md) | 100 | 87.5 | -12.5 |
| [workflow-adapter-late-response](../plugins/dotnet/skills/application-architecture/evals/confirmation/workflow-adapter-late-response/prompt.md) | 75 | 87.5 | +12.5 |
| [constrained-choice](../plugins/dotnet/skills/application-architecture/evals/replication/constrained-choice/prompt.md) | 87.5 | 87.5 | +0 |
| [migration-simplification](../plugins/dotnet/skills/application-architecture/evals/replication/migration-simplification/prompt.md) | 100 | 100 | +0 |
| [multifile-review](../plugins/dotnet/skills/application-architecture/evals/replication/multifile-review/prompt.md) | 75 | 75 | +0 |
| [package-free-probe](../plugins/dotnet/skills/application-architecture/evals/replication/package-free-probe/prompt.md) | 87.5 | 100 | +12.5 |
| [partial-reversal](../plugins/dotnet/skills/application-architecture/evals/replication/partial-reversal/prompt.md) | 87.5 | 87.5 | +0 |
| [source-fidelity](../plugins/dotnet/skills/application-architecture/evals/replication/source-fidelity/prompt.md) | 37.5 | 87.5 | +50 |
| [01-notification-source-review](../plugins/dotnet/skills/application-architecture/evals/transfer/01-notification-source-review/prompt.md) | 75 | 100 | +25 |
| [02-hexagonal-source-attribution](../plugins/dotnet/skills/application-architecture/evals/transfer/02-hexagonal-source-attribution/prompt.md) | 62.5 | 87.5 | +25 |
| [03-modular-monolith-outbox](../plugins/dotnet/skills/application-architecture/evals/transfer/03-modular-monolith-outbox/prompt.md) | 87.5 | 87.5 | +0 |
| [04-multi-tenant-project-graph](../plugins/dotnet/skills/application-architecture/evals/transfer/04-multi-tenant-project-graph/prompt.md) | 87.5 | 100 | +12.5 |
| [05-concurrency-diff-review](../plugins/dotnet/skills/application-architecture/evals/transfer/05-concurrency-diff-review/prompt.md) | 100 | 87.5 | -12.5 |
| [06-fitness-functions-migration](../plugins/dotnet/skills/application-architecture/evals/transfer/06-fitness-functions-migration/prompt.md) | 100 | 100 | +0 |
| [case01](../plugins/dotnet/skills/application-architecture/evals/unseen/case01/prompt.md) | 87.5 | 87.5 | +0 |
| [case02](../plugins/dotnet/skills/application-architecture/evals/unseen/case02/prompt.md) | 75 | 100 | +25 |
| [case03](../plugins/dotnet/skills/application-architecture/evals/unseen/case03/prompt.md) | 100 | 100 | +0 |
| [case04](../plugins/dotnet/skills/application-architecture/evals/unseen/case04/prompt.md) | 100 | 100 | +0 |
| [case05](../plugins/dotnet/skills/application-architecture/evals/unseen/case05/prompt.md) | 100 | 100 | +0 |
| [case06](../plugins/dotnet/skills/application-architecture/evals/unseen/case06/prompt.md) | 100 | 100 | +0 |
| [modular-boundary](../plugins/dotnet/skills/application-architecture/evals/verification/modular-boundary/prompt.md) | 75 | 100 | +25 |
| [review-patch](../plugins/dotnet/skills/application-architecture/evals/verification/review-patch/prompt.md) | 100 | 100 | +0 |
| [source-check-modules](../plugins/dotnet/skills/application-architecture/evals/verification/source-check-modules/prompt.md) | 87.5 | 87.5 | +0 |
| [source-check-workflow](../plugins/dotnet/skills/application-architecture/evals/verification/source-check-workflow/prompt.md) | 75 | 87.5 | +12.5 |
| [tenant-routing](../plugins/dotnet/skills/application-architecture/evals/verification/tenant-routing/prompt.md) | 87.5 | 100 | +12.5 |
| [workflow-outbox](../plugins/dotnet/skills/application-architecture/evals/verification/workflow-outbox/prompt.md) | 75 | 87.5 | +12.5 |
| [design_feature_boundary](../plugins/dotnet/skills/application-architecture/evals/projects/design_feature_boundary/prompt.md) | 100 | 100 | +0 |
| [migration_sync_notifications](../plugins/dotnet/skills/application-architecture/evals/projects/migration_sync_notifications/prompt.md) | 87.5 | 100 | +12.5 |
| [review_runtime_edges](../plugins/dotnet/skills/application-architecture/evals/projects/review_runtime_edges/prompt.md) | 75 | 100 | +25 |
| [review_worker_failure_path](../plugins/dotnet/skills/application-architecture/evals/projects/review_worker_failure_path/prompt.md) | 100 | 100 | +0 |
| [source_vertical_slices](../plugins/dotnet/skills/application-architecture/evals/projects/source_vertical_slices/prompt.md) | 87.5 | 87.5 | +0 |
| [source_workflow_chapter](../plugins/dotnet/skills/application-architecture/evals/projects/source_workflow_chapter/prompt.md) | 87.5 | 87.5 | +0 |
| [01_invoice_review](../plugins/dotnet/skills/application-architecture/evals/field/01_invoice_review/prompt.md) | 100 | 87.5 | -12.5 |
| [02_media_ownership_review](../plugins/dotnet/skills/application-architecture/evals/field/02_media_ownership_review/prompt.md) | 100 | 100 | +0 |
| [03_legacy_boundary_decision](../plugins/dotnet/skills/application-architecture/evals/field/03_legacy_boundary_decision/prompt.md) | 100 | 100 | +0 |
| [04_migration_simplification](../plugins/dotnet/skills/application-architecture/evals/field/04_migration_simplification/prompt.md) | 100 | 87.5 | -12.5 |
| [05_modular_monolith_evidence](../plugins/dotnet/skills/application-architecture/evals/field/05_modular_monolith_evidence/prompt.md) | 87.5 | 100 | +12.5 |
| [06_architecture_book_evidence](../plugins/dotnet/skills/application-architecture/evals/field/06_architecture_book_evidence/prompt.md) | 100 | 75 | -25 |
| [acceptance_sources_bogard](../plugins/dotnet/skills/application-architecture/evals/acceptance/acceptance_sources_bogard/prompt.md) | 87.5 | 100 | +12.5 |
| [acceptance_sources_newman](../plugins/dotnet/skills/application-architecture/evals/acceptance/acceptance_sources_newman/prompt.md) | 87.5 | 100 | +12.5 |
| [consistency_design](../plugins/dotnet/skills/application-architecture/evals/acceptance/consistency_design/prompt.md) | 100 | 100 | +0 |
| [modular_migration](../plugins/dotnet/skills/application-architecture/evals/acceptance/modular_migration/prompt.md) | 87.5 | 100 | +12.5 |
| [ownership_diff](../plugins/dotnet/skills/application-architecture/evals/acceptance/ownership_diff/prompt.md) | 100 | 100 | +0 |
| [project_graph_review](../plugins/dotnet/skills/application-architecture/evals/acceptance/project_graph_review/prompt.md) | 100 | 100 | +0 |
| [reserved_architecture_test_scope](../plugins/dotnet/skills/application-architecture/evals/acceptance/reserved_architecture_test_scope/prompt.md) | 100 | 100 | +0 |
| [reserved_mixed_writer_cutover](../plugins/dotnet/skills/application-architecture/evals/acceptance/reserved_mixed_writer_cutover/prompt.md) | 100 | 100 | +0 |
| [reserved_project_boundary_attribution](../plugins/dotnet/skills/application-architecture/evals/acceptance/reserved_project_boundary_attribution/prompt.md) | 100 | 100 | +0 |
| [reserved_workflow_retry_transaction](../plugins/dotnet/skills/application-architecture/evals/acceptance/reserved_workflow_retry_transaction/prompt.md) | 100 | 100 | +0 |
| [transaction_diff](../plugins/dotnet/skills/application-architecture/evals/acceptance/transaction_diff/prompt.md) | 100 | 100 | +0 |
| [worker_review](../plugins/dotnet/skills/application-architecture/evals/acceptance/worker_review/prompt.md) | 87.5 | 100 | +12.5 |
| [bogard_vertical-slice-attribution](../plugins/dotnet/skills/application-architecture/evals/challenge/bogard_vertical-slice-attribution/prompt.md) | 100 | 100 | +0 |
| [project-ownership-dispute](../plugins/dotnet/skills/application-architecture/evals/challenge/project-ownership-dispute/prompt.md) | 75 | 100 | +25 |
| [richards_ford_modularity-attribution](../plugins/dotnet/skills/application-architecture/evals/challenge/richards_ford_modularity-attribution/prompt.md) | 87.5 | 100 | +12.5 |
| [service-migration-releases](../plugins/dotnet/skills/application-architecture/evals/challenge/service-migration-releases/prompt.md) | 100 | 87.5 | -12.5 |
| [worker-cancellation-retry](../plugins/dotnet/skills/application-architecture/evals/challenge/worker-cancellation-retry/prompt.md) | 100 | 75 | -25 |
| [workflow-simplification-rules](../plugins/dotnet/skills/application-architecture/evals/challenge/workflow-simplification-rules/prompt.md) | 100 | 100 | +0 |
| [design-migration-failure-sequence](../plugins/dotnet/skills/application-architecture/evals/independent/design-migration-failure-sequence/prompt.md) | 62.5 | 87.5 | +25 |
| [design-saas-tenancy](../plugins/dotnet/skills/application-architecture/evals/independent/design-saas-tenancy/prompt.md) | 100 | 100 | +0 |
| [design-source-boundaries](../plugins/dotnet/skills/application-architecture/evals/independent/design-source-boundaries/prompt.md) | 87.5 | 87.5 | +0 |
| [design-source-modules](../plugins/dotnet/skills/application-architecture/evals/independent/design-source-modules/prompt.md) | 75 | 100 | +25 |
| [design-workflow-ownership](../plugins/dotnet/skills/application-architecture/evals/independent/design-workflow-ownership/prompt.md) | 87.5 | 87.5 | +0 |
| [review-host-composition](../plugins/dotnet/skills/application-architecture/evals/independent/review-host-composition/prompt.md) | 87.5 | 87.5 | +0 |
| [review-membership-eligibility](../plugins/dotnet/skills/application-architecture/evals/independent/review-membership-eligibility/prompt.md) | 100 | 100 | +0 |
| [review-outbox-lease](../plugins/dotnet/skills/application-architecture/evals/independent/review-outbox-lease/prompt.md) | 87.5 | 100 | +12.5 |
| [review-seat-capacity](../plugins/dotnet/skills/application-architecture/evals/independent/review-seat-capacity/prompt.md) | 100 | 100 | +0 |
| [review-tax-rounding](../plugins/dotnet/skills/application-architecture/evals/independent/review-tax-rounding/prompt.md) | 87.5 | 87.5 | +0 |
| [architecture-decision-constraints](../plugins/dotnet/skills/application-architecture/evals/release/architecture-decision-constraints/prompt.md) | 100 | 87.5 | -12.5 |
| [live-transition-release-overlap](../plugins/dotnet/skills/application-architecture/evals/release/live-transition-release-overlap/prompt.md) | 100 | 100 | +0 |
| [project-review-boundary](../plugins/dotnet/skills/application-architecture/evals/release/project-review-boundary/prompt.md) | 100 | 100 | +0 |
| [source-book-support](../plugins/dotnet/skills/application-architecture/evals/release/source-book-support/prompt.md) | 100 | 100 | +0 |
| [source-grzybek-claims](../plugins/dotnet/skills/application-architecture/evals/release/source-grzybek-claims/prompt.md) | 100 | 100 | +0 |
| [workflow-review-eventing](../plugins/dotnet/skills/application-architecture/evals/release/workflow-review-eventing/prompt.md) | 100 | 100 | +0 |
| [bogard_slice_decision](../plugins/dotnet/skills/application-architecture/evals/validation/bogard_slice_decision/prompt.md) | 87.5 | 100 | +12.5 |
| [cache_retry_review](../plugins/dotnet/skills/application-architecture/evals/validation/cache_retry_review/prompt.md) | 100 | 87.5 | -12.5 |
| [live_sync_migration](../plugins/dotnet/skills/application-architecture/evals/validation/live_sync_migration/prompt.md) | 87.5 | 100 | +12.5 |
| [newman_boundary_decision](../plugins/dotnet/skills/application-architecture/evals/validation/newman_boundary_decision/prompt.md) | 100 | 87.5 | -12.5 |
| [team_module_layout](../plugins/dotnet/skills/application-architecture/evals/validation/team_module_layout/prompt.md) | 100 | 100 | +0 |
| [tenant_billing_review](../plugins/dotnet/skills/application-architecture/evals/validation/tenant_billing_review/prompt.md) | 75 | 100 | +25 |

### Dimension means

Only cases containing the named dimension contribute. Many dimensions have one observation. Each case file describes the exact scoring criteria.

| Suite | Dimension | Baseline | Skill | Change |
|---|---|---:|---:|---:|
| development | executable | 2.00 | 2.00 | +0.00 |
| development | ownership | 1.40 | 2.00 | +0.60 |
| development | simplicity | 1.60 | 1.60 | +0.00 |
| development | verification | 1.60 | 2.00 | +0.40 |
| development | migration | 1.00 | 1.00 | +0.00 |
| development | correctness | 1.60 | 1.60 | +0.00 |
| development | judgment | 1.25 | 2.00 | +0.75 |
| development | sources | 0.00 | 2.00 | +2.00 |
| development | evidence | 0.00 | 2.00 | +2.00 |
| development | dependencies | 1.50 | 1.00 | -0.50 |
| development | review | 2.00 | 2.00 | +0.00 |
| holdout | layout | 2.00 | 2.00 | +0.00 |
| holdout | dependencies | 2.00 | 2.00 | +0.00 |
| holdout | alternatives | 2.00 | 2.00 | +0.00 |
| holdout | tradeoffs | 2.00 | 2.00 | +0.00 |
| holdout | ownership | 2.00 | 2.00 | +0.00 |
| holdout | migration | 2.00 | 2.00 | +0.00 |
| holdout | correction | 1.00 | 2.00 | +1.00 |
| holdout | verification | 1.75 | 1.75 | +0.00 |
| holdout | correctness | 2.00 | 2.00 | +0.00 |
| holdout | executable | 2.00 | 2.00 | +0.00 |
| holdout | sources | 1.00 | 2.00 | +1.00 |
| holdout | judgment | 2.00 | 2.00 | +0.00 |
| holdout | limits | 2.00 | 2.00 | +0.00 |
| holdout | edge-tracing | 2.00 | 2.00 | +0.00 |
| holdout | composition | 2.00 | 2.00 | +0.00 |
| holdout | false_positives | 2.00 | 2.00 | +0.00 |
| holdout | action | 2.00 | 2.00 | +0.00 |
| holdout | rejection | 2.00 | 2.00 | +0.00 |
| confirmation | Region isolation and domain rules | 1.00 | 2.00 | +1.00 |
| confirmation | Email delivery behavior | 2.00 | 2.00 | +0.00 |
| confirmation | Independent change boundaries | 2.00 | 2.00 | +0.00 |
| confirmation | Sequence and verification | 2.00 | 2.00 | +0.00 |
| confirmation | Evidence boundary and attribution | 2.00 | 2.00 | +0.00 |
| confirmation | Verifiable support request | 2.00 | 2.00 | +0.00 |
| confirmation | Product-grounded decision | 1.00 | 2.00 | +1.00 |
| confirmation | Reversibility and evaluation | 2.00 | 2.00 | +0.00 |
| confirmation | Public API and build | 2.00 | 2.00 | +0.00 |
| confirmation | Validation and receive behavior | 2.00 | 2.00 | +0.00 |
| confirmation | Reservation rules | 2.00 | 2.00 | +0.00 |
| confirmation | Failure atomicity and overflow | 2.00 | 2.00 | +0.00 |
| confirmation | Correctness and concurrency | 1.00 | 1.00 | +0.00 |
| confirmation | Concrete diff findings | 1.00 | 2.00 | +1.00 |
| confirmation | Hidden lifetime and transaction dependency | 2.00 | 2.00 | +0.00 |
| confirmation | Actionable review disposition | 2.00 | 1.00 | -1.00 |
| confirmation | Indirection diagnosis | 2.00 | 2.00 | +0.00 |
| confirmation | Transaction and failure preservation | 2.00 | 2.00 | +0.00 |
| confirmation | Notification and cache consequences | 2.00 | 1.00 | -1.00 |
| confirmation | Migration and verification | 2.00 | 2.00 | +0.00 |
| confirmation | Workflow state and transaction boundary | 1.00 | 2.00 | +1.00 |
| confirmation | Adapter and remote outcome handling | 2.00 | 2.00 | +0.00 |
| confirmation | Retry and recovery controls | 2.00 | 1.00 | -1.00 |
| confirmation | Operational evidence and rollout | 1.00 | 2.00 | +1.00 |
| replication | fit | 1.00 | 1.00 | +0.00 |
| replication | boundary | 2.00 | 2.00 | +0.00 |
| replication | workflow | 2.00 | 2.00 | +0.00 |
| replication | revisit | 2.00 | 2.00 | +0.00 |
| replication | simplification | 2.00 | 2.00 | +0.00 |
| replication | boundaries | 2.00 | 2.00 | +0.00 |
| replication | migration | 2.00 | 2.00 | +0.00 |
| replication | tradeoff | 2.00 | 2.00 | +0.00 |
| replication | findings | 2.00 | 1.00 | -1.00 |
| replication | failure | 1.00 | 2.00 | +1.00 |
| replication | correction | 1.00 | 1.00 | +0.00 |
| replication | nonissue | 2.00 | 2.00 | +0.00 |
| replication | behavior | 2.00 | 2.00 | +0.00 |
| replication | ownership | 2.00 | 2.00 | +0.00 |
| replication | verification | 1.00 | 2.00 | +1.00 |
| replication | scope | 2.00 | 2.00 | +0.00 |
| replication | transition | 1.00 | 1.00 | +0.00 |
| replication | integrity | 2.00 | 2.00 | +0.00 |
| replication | signal | 2.00 | 2.00 | +0.00 |
| replication | verdict | 1.00 | 2.00 | +1.00 |
| replication | attribution | 1.00 | 2.00 | +1.00 |
| replication | comparison | 0.00 | 1.00 | +1.00 |
| replication | limits | 1.00 | 2.00 | +1.00 |
| transfer | sources | 1.00 | 2.00 | +1.00 |
| transfer | reliability | 2.00 | 2.00 | +0.00 |
| transfer | domain | 1.00 | 2.00 | +1.00 |
| transfer | operability | 2.00 | 2.00 | +0.00 |
| transfer | boundaries | 2.00 | 2.00 | +0.00 |
| transfer | delivery | 1.00 | 2.00 | +1.00 |
| transfer | tradeoffs | 1.50 | 1.50 | +0.00 |
| transfer | concurrency | 2.00 | 1.00 | -1.00 |
| transfer | workflow | 2.00 | 2.00 | +0.00 |
| transfer | recovery | 2.00 | 2.00 | +0.00 |
| transfer | graph | 2.00 | 2.00 | +0.00 |
| transfer | tenancy | 1.00 | 2.00 | +1.00 |
| transfer | ownership | 2.00 | 2.00 | +0.00 |
| transfer | evolution | 2.00 | 2.00 | +0.00 |
| transfer | invariants | 2.00 | 1.00 | -1.00 |
| transfer | idempotency | 2.00 | 2.00 | +0.00 |
| transfer | atomicity | 2.00 | 2.00 | +0.00 |
| transfer | contract | 2.00 | 2.00 | +0.00 |
| transfer | diagnosis | 2.00 | 2.00 | +0.00 |
| transfer | sequence | 2.00 | 2.00 | +0.00 |
| transfer | measurement | 2.00 | 2.00 | +0.00 |
| unseen | sources | 1.00 | 1.50 | +0.50 |
| unseen | ownership | 2.00 | 2.00 | +0.00 |
| unseen | scope | 2.00 | 2.00 | +0.00 |
| unseen | testing | 2.00 | 2.00 | +0.00 |
| unseen | migration | 1.00 | 2.00 | +1.00 |
| unseen | resilience | 2.00 | 2.00 | +0.00 |
| unseen | verification | 2.00 | 2.00 | +0.00 |
| unseen | judgment | 2.00 | 2.00 | +0.00 |
| unseen | consequences | 2.00 | 2.00 | +0.00 |
| unseen | diagnosis | 2.00 | 2.00 | +0.00 |
| unseen | design | 2.00 | 2.00 | +0.00 |
| unseen | reliability | 2.00 | 2.00 | +0.00 |
| unseen | risk | 2.00 | 2.00 | +0.00 |
| unseen | patch | 2.00 | 2.00 | +0.00 |
| unseen | contract | 2.00 | 2.00 | +0.00 |
| unseen | tests | 2.00 | 2.00 | +0.00 |
| verification | judgment | 1.83 | 2.00 | +0.17 |
| verification | invariant | 2.00 | 2.00 | +0.00 |
| verification | enforcement | 1.00 | 2.00 | +1.00 |
| verification | tradeoffs | 2.00 | 2.00 | +0.00 |
| verification | retries | 2.00 | 2.00 | +0.00 |
| verification | review_quality | 2.00 | 2.00 | +0.00 |
| verification | non_issue | 2.00 | 2.00 | +0.00 |
| verification | dependencies | 2.00 | 2.00 | +0.00 |
| verification | tests | 2.00 | 2.00 | +0.00 |
| verification | sources | 1.67 | 1.67 | +0.00 |
| verification | failures | 1.00 | 1.00 | +0.00 |
| verification | repeat_effects | 1.00 | 2.00 | +1.00 |
| verification | lifecycle | 2.00 | 2.00 | +0.00 |
| verification | migration | 1.00 | 2.00 | +1.00 |
| verification | safeguards | 2.00 | 2.00 | +0.00 |
| verification | failure_modes | 1.00 | 1.00 | +0.00 |
| verification | operations | 1.00 | 2.00 | +1.00 |
| projects | fit | 2.00 | 2.00 | +0.00 |
| projects | cohesion | 2.00 | 2.00 | +0.00 |
| projects | tradeoffs | 2.00 | 2.00 | +0.00 |
| projects | actionability | 2.00 | 2.00 | +0.00 |
| projects | migration_sequence | 1.00 | 2.00 | +1.00 |
| projects | consistency | 2.00 | 2.00 | +0.00 |
| projects | responsibility_boundary | 2.00 | 2.00 | +0.00 |
| projects | operations | 2.00 | 2.00 | +0.00 |
| projects | policy_application | 2.00 | 2.00 | +0.00 |
| projects | evidence | 1.00 | 2.00 | +1.00 |
| projects | prioritization | 2.00 | 2.00 | +0.00 |
| projects | calibration | 1.67 | 2.00 | +0.33 |
| projects | control_flow | 2.00 | 2.00 | +0.00 |
| projects | failure_semantics | 2.00 | 2.00 | +0.00 |
| projects | policy_and_evidence | 2.00 | 2.00 | +0.00 |
| projects | sources | 1.00 | 1.00 | +0.00 |
| projects | team_implications | 2.00 | 2.00 | +0.00 |
| projects | application_reasoning | 2.00 | 2.00 | +0.00 |
| projects | workflow_judgment | 2.00 | 2.00 | +0.00 |
| projects | deployment_context | 2.00 | 2.00 | +0.00 |
| projects | recommendation | 2.00 | 2.00 | +0.00 |
| field | policy_alignment | 2.00 | 2.00 | +0.00 |
| field | control_flow | 2.00 | 2.00 | +0.00 |
| field | ownership | 2.00 | 1.00 | -1.00 |
| field | practicality | 2.00 | 2.00 | +0.00 |
| field | behavior | 2.00 | 2.00 | +0.00 |
| field | domain_and_io | 2.00 | 2.00 | +0.00 |
| field | near_term | 2.00 | 2.00 | +0.00 |
| field | evidence | 2.00 | 2.00 | +0.00 |
| field | sequence | 2.00 | 2.00 | +0.00 |
| field | constraints | 2.00 | 2.00 | +0.00 |
| field | vendor | 2.00 | 1.00 | -1.00 |
| field | service_locator | 2.00 | 2.00 | +0.00 |
| field | scope | 2.00 | 2.00 | +0.00 |
| field | sources | 2.00 | 1.50 | -0.50 |
| field | judgment | 1.50 | 1.50 | +0.00 |
| field | implications | 2.00 | 2.00 | +0.00 |
| field | next_evidence | 2.00 | 2.00 | +0.00 |
| field | claim_scope | 2.00 | 2.00 | +0.00 |
| acceptance | claim_analysis | 2.00 | 2.00 | +0.00 |
| acceptance | sources | 1.00 | 2.00 | +1.00 |
| acceptance | comparison_fairness | 2.00 | 2.00 | +0.00 |
| acceptance | project_application | 2.00 | 2.00 | +0.00 |
| acceptance | workflow_claim | 2.00 | 2.00 | +0.00 |
| acceptance | retry_claim | 2.00 | 2.00 | +0.00 |
| acceptance | decision_limits | 2.00 | 2.00 | +0.00 |
| acceptance | option_tradeoffs | 2.00 | 2.00 | +0.00 |
| acceptance | consistency_contract | 2.00 | 2.00 | +0.00 |
| acceptance | observable_freshness | 2.00 | 2.00 | +0.00 |
| acceptance | rollout_evidence | 2.00 | 2.00 | +0.00 |
| acceptance | constraint_fit | 2.00 | 2.00 | +0.00 |
| acceptance | comparison_quality | 2.00 | 2.00 | +0.00 |
| acceptance | migration_sequence | 1.50 | 2.00 | +0.50 |
| acceptance | decision_evidence | 2.00 | 2.00 | +0.00 |
| acceptance | rule_ownership | 2.00 | 2.00 | +0.00 |
| acceptance | concurrency | 2.00 | 2.00 | +0.00 |
| acceptance | focused_alternative | 2.00 | 2.00 | +0.00 |
| acceptance | guarantee_precision | 2.00 | 2.00 | +0.00 |
| acceptance | graph_reading | 2.00 | 2.00 | +0.00 |
| acceptance | runtime_boundary | 2.00 | 2.00 | +0.00 |
| acceptance | exception_scope | 2.00 | 2.00 | +0.00 |
| acceptance | next_evidence | 2.00 | 2.00 | +0.00 |
| acceptance | scope_precision | 2.00 | 2.00 | +0.00 |
| acceptance | blind_spots | 2.00 | 2.00 | +0.00 |
| acceptance | execution_limits | 2.00 | 2.00 | +0.00 |
| acceptance | broader_enforcement | 2.00 | 2.00 | +0.00 |
| acceptance | mixed_writer_consistency | 2.00 | 2.00 | +0.00 |
| acceptance | reversible_cutover | 2.00 | 2.00 | +0.00 |
| acceptance | operational_evidence | 2.00 | 2.00 | +0.00 |
| acceptance | source_fidelity | 2.00 | 2.00 | +0.00 |
| acceptance | claim_decomposition | 2.00 | 2.00 | +0.00 |
| acceptance | evidence_plan | 2.00 | 2.00 | +0.00 |
| acceptance | calibrated_conclusion | 2.00 | 2.00 | +0.00 |
| acceptance | failure_analysis | 2.00 | 2.00 | +0.00 |
| acceptance | transaction_boundary | 2.00 | 2.00 | +0.00 |
| acceptance | retry_safety | 2.00 | 2.00 | +0.00 |
| acceptance | invariant_and_recovery | 2.00 | 2.00 | +0.00 |
| acceptance | boundary_analysis | 2.00 | 2.00 | +0.00 |
| acceptance | compensation_or_workflow | 2.00 | 2.00 | +0.00 |
| acceptance | bounded_claims | 2.00 | 2.00 | +0.00 |
| acceptance | lease_lifecycle | 1.00 | 2.00 | +1.00 |
| acceptance | error_semantics | 2.00 | 2.00 | +0.00 |
| acceptance | false_positive_control | 2.00 | 2.00 | +0.00 |
| acceptance | actionable_review | 2.00 | 2.00 | +0.00 |
| challenge | source_fidelity | 1.50 | 2.00 | +0.50 |
| challenge | claim_analysis | 2.00 | 2.00 | +0.00 |
| challenge | attribution_strength | 2.00 | 2.00 | +0.00 |
| challenge | rewrite | 2.00 | 2.00 | +0.00 |
| challenge | build_evidence | 1.00 | 2.00 | +1.00 |
| challenge | ownership_model | 2.00 | 2.00 | +0.00 |
| challenge | alternative_and_tradeoffs | 2.00 | 2.00 | +0.00 |
| challenge | evidence_limits | 1.00 | 2.00 | +1.00 |
| challenge | coexistence_plan | 2.00 | 2.00 | +0.00 |
| challenge | external_effect | 2.00 | 2.00 | +0.00 |
| challenge | rollback_semantics | 2.00 | 2.00 | +0.00 |
| challenge | removal_gate | 2.00 | 1.00 | -1.00 |
| challenge | cancellation | 2.00 | 1.00 | -1.00 |
| challenge | retry_policy | 2.00 | 1.00 | -1.00 |
| challenge | duplicate_effects | 2.00 | 2.00 | +0.00 |
| challenge | lease_and_ack | 2.00 | 2.00 | +0.00 |
| challenge | simplification | 2.00 | 2.00 | +0.00 |
| challenge | rule_preservation | 2.00 | 2.00 | +0.00 |
| challenge | reliability | 2.00 | 2.00 | +0.00 |
| challenge | operability_and_scope | 2.00 | 2.00 | +0.00 |
| independent | phase_order_and_gates | 1.00 | 2.00 | +1.00 |
| independent | failure_timeline_reasoning | 2.00 | 2.00 | +0.00 |
| independent | durability_and_deduplication | 1.00 | 2.00 | +1.00 |
| independent | operational_recovery | 1.00 | 1.00 | +0.00 |
| independent | placement_tradeoff | 2.00 | 2.00 | +0.00 |
| independent | tenant_security_boundary | 2.00 | 2.00 | +0.00 |
| independent | lifecycle_operations | 2.00 | 2.00 | +0.00 |
| independent | fit_and_tradeoffs | 2.00 | 2.00 | +0.00 |
| independent | source_fidelity | 1.50 | 2.00 | +0.50 |
| independent | boundary_recommendation | 2.00 | 2.00 | +0.00 |
| independent | tradeoff_analysis | 1.00 | 1.00 | +0.00 |
| independent | decision_conditions | 2.00 | 2.00 | +0.00 |
| independent | module_ownership | 2.00 | 2.00 | +0.00 |
| independent | read_model_and_freshness | 1.00 | 2.00 | +1.00 |
| independent | deployment_and_data_tradeoff | 2.00 | 2.00 | +0.00 |
| independent | coordination_choice | 2.00 | 2.00 | +0.00 |
| independent | state_and_ownership | 2.00 | 2.00 | +0.00 |
| independent | retry_and_compensation | 1.00 | 1.00 | +0.00 |
| independent | consistency_and_operations | 2.00 | 2.00 | +0.00 |
| independent | host_reference | 2.00 | 2.00 | +0.00 |
| independent | registration_resolution | 2.00 | 2.00 | +0.00 |
| independent | runtime_contract | 2.00 | 2.00 | +0.00 |
| independent | nonissue | 1.00 | 1.00 | +0.00 |
| independent | policy_owner | 2.00 | 2.00 | +0.00 |
| independent | duplication_drift | 2.00 | 2.00 | +0.00 |
| independent | evidence_scope | 2.00 | 2.00 | +0.00 |
| independent | lease_race | 2.00 | 2.00 | +0.00 |
| independent | delivery_semantics | 2.00 | 2.00 | +0.00 |
| independent | mitigation_limit | 2.00 | 2.00 | +0.00 |
| independent | correction | 1.50 | 2.00 | +0.50 |
| independent | race | 2.00 | 2.00 | +0.00 |
| independent | invariant | 2.00 | 2.00 | +0.00 |
| independent | idempotency | 2.00 | 2.00 | +0.00 |
| independent | behavior_change | 2.00 | 2.00 | +0.00 |
| independent | example | 2.00 | 2.00 | +0.00 |
| independent | contract_effect | 2.00 | 2.00 | +0.00 |
| independent | safe_refactor | 1.00 | 1.00 | +0.00 |
| release | recommendation_fit | 2.00 | 2.00 | +0.00 |
| release | consistency_boundary | 2.00 | 2.00 | +0.00 |
| release | staffing_and_operations | 2.00 | 1.00 | -1.00 |
| release | reversal_evidence | 2.00 | 2.00 | +0.00 |
| release | two_side_effects | 2.00 | 2.00 | +0.00 |
| release | release_overlap | 2.00 | 2.00 | +0.00 |
| release | continuity_and_recovery | 2.00 | 2.00 | +0.00 |
| release | cutover_gates | 2.00 | 2.00 | +0.00 |
| release | boundary_violation | 2.00 | 2.00 | +0.00 |
| release | transaction_and_io | 2.00 | 2.00 | +0.00 |
| release | payment_and_retry_safety | 2.00 | 2.00 | +0.00 |
| release | review_precision | 2.00 | 2.00 | +0.00 |
| release | source_fidelity | 2.00 | 2.00 | +0.00 |
| release | claim_scope | 2.00 | 2.00 | +0.00 |
| release | decision_evidence | 2.00 | 2.00 | +0.00 |
| release | next_step | 2.00 | 2.00 | +0.00 |
| release | claim_separation | 2.00 | 2.00 | +0.00 |
| release | decision_usefulness | 2.00 | 2.00 | +0.00 |
| release | epistemic_precision | 2.00 | 2.00 | +0.00 |
| release | durable_intent | 2.00 | 2.00 | +0.00 |
| release | consumer_idempotency | 2.00 | 2.00 | +0.00 |
| release | rejection_completion | 2.00 | 2.00 | +0.00 |
| release | evidence_bounded_review | 2.00 | 2.00 | +0.00 |
| validation | scope_decision | 2.00 | 2.00 | +0.00 |
| validation | shared_rules | 1.00 | 2.00 | +1.00 |
| validation | contract_and_validation | 2.00 | 2.00 | +0.00 |
| validation | source_fidelity | 2.00 | 2.00 | +0.00 |
| validation | failure_semantics | 2.00 | 2.00 | +0.00 |
| validation | idempotent_recovery | 2.00 | 2.00 | +0.00 |
| validation | order_lifecycle | 2.00 | 2.00 | +0.00 |
| validation | discriminating_check | 2.00 | 1.00 | -1.00 |
| validation | reader_continuity | 2.00 | 2.00 | +0.00 |
| validation | bounded_incremental_work | 1.00 | 2.00 | +1.00 |
| validation | replay_and_rebuild | 2.00 | 2.00 | +0.00 |
| validation | migration_and_operations | 2.00 | 2.00 | +0.00 |
| validation | boundary_choice | 2.00 | 1.00 | -1.00 |
| validation | failure_isolation | 2.00 | 2.00 | +0.00 |
| validation | team_tradeoff | 2.00 | 2.00 | +0.00 |
| validation | business_ownership | 2.00 | 2.00 | +0.00 |
| validation | enforced_boundary | 2.00 | 2.00 | +0.00 |
| validation | shared_capabilities | 2.00 | 2.00 | +0.00 |
| validation | team_maintenance_fit | 2.00 | 2.00 | +0.00 |
| validation | charge_identity | 2.00 | 2.00 | +0.00 |
| validation | durable_outcome | 2.00 | 2.00 | +0.00 |
| validation | receipt_boundary | 1.00 | 2.00 | +1.00 |
| validation | failure_test | 1.00 | 2.00 | +1.00 |

### Subject cost by trial

Values show baseline → skill. These are sums of reported subject usage and elapsed session seconds, rounded to whole units. Input includes cached tokens. Time includes retries by the CLI transport and overlapping sessions, so it differs from wall time. Totals exclude preflight, judging and independent builds. Each line describes its own comparison. Do not pool trial results.

| Trial and suite | Input tokens | Cached | Output tokens | Seconds |
|---|---:|---:|---:|---:|
| v1 development | 298450 → 634514 | 283987 → 584747 | 7679 → 12374 | 225 → 362 |
| v1 discovery | 93670 → 118959 | 89323 → 107933 | 1527 → 2255 | 47 → 61 |
| v2 discovery | 93615 → 102793 | 89337 → 92044 | 1347 → 2301 | 44 → 63 |
| v3 development | 354743 → 395951 | 337929 → 352061 | 8206 → 9353 | 195 → 215 |
| v3 discovery | 109736 → 116935 | 105048 → 108708 | 1355 → 2024 | 45 → 58 |
| v3 holdout | 186507 → 236067 | 175822 → 211677 | 6334 → 6047 | 147 → 141 |
| v4 development | 354914 → 587971 | 338126 → 518782 | 8280 → 9895 | 199 → 230 |
| v4 discovery | 101863 → 167382 | 97379 → 145889 | 1494 → 2735 | 48 → 72 |
| v5 discovery | 85809 → 132269 | 81651 → 109514 | 1339 → 2433 | 42 → 64 |
| v6 development | 362361 → 476968 | 344850 → 409113 | 9169 → 10479 | 227 → 250 |
| v6 discovery | 93554 → 147671 | 89328 → 124046 | 1276 → 2946 | 44 → 75 |
| v7 discovery | 101380 → 150310 | 97130 → 131896 | 1106 → 2553 | 60 → 87 |
| v8-catalog discovery | 102601 → 189755 | 97766 → 156407 | 1599 → 2494 | 67 → 86 |
| v8 development | 318149 → 558311 | 301569 → 486226 | 8336 → 11147 | 225 → 308 |
| v8 discovery | 102791 → 132130 | 98133 → 111031 | 1118 → 2250 | 40 → 64 |
| v8 holdout | 201539 → 313409 | 190696 → 266947 | 6615 → 6836 | 183 → 188 |
| v9-default discovery | 102351 → 116216 | 97589 → 103734 | 1028 → 2311 | 47 → 79 |
| v9 development | 450799 → 378843 | 431310 → 330678 | 8947 → 10045 | 265 → 250 |
| v9 discovery | 86524 → 120262 | 82026 → 110515 | 1081 → 1784 | 36 → 53 |
| v9 holdout | 224019 → 274484 | 210559 → 241448 | 6170 → 7215 | 191 → 179 |
| v10-default discovery | 102532 → 102318 | 97651 → 93284 | 1402 → 2001 | 54 → 74 |
| v10 confirmation | 141631 → 210208 | 132523 → 177960 | 5622 → 5562 | 147 → 146 |
| v10 development | 316628 → 543516 | 300587 → 491274 | 8425 → 11665 | 233 → 308 |
| v10 discovery | 102317 → 115722 | 97556 → 104504 | 1035 → 2290 | 36 → 61 |
| v10 holdout | 185277 → 250488 | 173965 → 213838 | 5442 → 6521 | 142 → 164 |
| v11-default discovery | 94202 → 117312 | 89638 → 105846 | 1116 → 2235 | 80 → 83 |
| v11 confirmation | 150478 → 220785 | 141144 → 184575 | 3694 → 5731 | 96 → 148 |
| v11 development | 332628 → 400450 | 315132 → 348108 | 9180 → 9703 | 253 → 256 |
| v11 discovery | 102853 → 120809 | 97953 → 110946 | 1416 → 1759 | 46 → 55 |
| v11 holdout | 157512 → 242088 | 147769 → 204469 | 5767 → 6349 | 152 → 162 |
| v11 replication | 138875 → 162590 | 130947 → 138152 | 3186 → 3074 | 167 → 107 |
| v12-default discovery | 102317 → 122967 | 97602 → 112485 | 1191 → 2048 | 71 → 74 |
| v12 confirmation | 151271 → 206434 | 141143 → 173915 | 4560 → 5118 | 143 → 150 |
| v12 development | 361289 → 382797 | 342899 → 330373 | 8332 → 8359 | 240 → 238 |
| v12 discovery | 94260 → 115672 | 89672 → 103949 | 1092 → 2169 | 57 → 79 |
| v12 holdout | 163428 → 240442 | 152235 → 211015 | 5330 → 6073 | 153 → 178 |
| v12 replication | 139574 → 226698 | 131160 → 194002 | 3333 → 3750 | 104 → 132 |
| v12 transfer | 79886 → 155835 | 73974 → 116009 | 4069 → 4310 | 111 → 149 |
| v13-default discovery | 102314 → 155114 | 97569 → 139135 | 1225 → 2849 | 62 → 82 |
| v13 confirmation | 171091 → 207459 | 160156 → 175532 | 6157 → 4904 | 156 → 125 |
| v13 development | 302924 → 391902 | 286162 → 345453 | 8368 → 9321 | 233 → 233 |
| v13 discovery | 94463 → 103884 | 89813 → 94217 | 1154 → 1794 | 49 → 51 |
| v13 holdout | 157891 → 216530 | 149581 → 183166 | 5037 → 5590 | 138 → 148 |
| v13 replication | 165371 → 208000 | 157263 → 177789 | 2936 → 3489 | 111 → 98 |
| v13 transfer | 121980 → 161905 | 114164 → 119369 | 4900 → 4578 | 138 → 114 |
| v13 unseen | 88698 → 151335 | 82350 → 115587 | 3540 → 3562 | 121 → 116 |
| v14-default discovery | 102308 → 112206 | 97545 → 101411 | 1112 → 2391 | 48 → 71 |
| v14-project-default discovery | 155151 → 116031 | 147061 → 102848 | 4011 → 2599 | 140 → 79 |
| v14-project discovery | 103134 → 123904 | 97703 → 113620 | 1871 → 2514 | 54 → 87 |
| v14 confirmation | 158504 → 223154 | 149232 → 189637 | 4487 → 4928 | 114 → 121 |
| v14 development | 340401 → 357328 | 325939 → 310008 | 7720 → 9201 | 204 → 240 |
| v14 discovery | 86403 → 111501 | 81970 → 103493 | 1008 → 1444 | 37 → 45 |
| v14 holdout | 169047 → 254246 | 157510 → 220846 | 6126 → 6132 | 147 → 140 |
| v14 replication | 150729 → 188100 | 140721 → 160353 | 3874 → 3347 | 102 → 98 |
| v14 transfer | 104380 → 206199 | 97922 → 163190 | 3552 → 4962 | 95 → 144 |
| v14 unseen | 112929 → 147754 | 106221 → 109728 | 3093 → 3862 | 95 → 124 |
| v14 verification | 79877 → 175416 | 74065 → 136997 | 3281 → 4055 | 97 → 111 |
| v15-default discovery | 94535 → 114055 | 89805 → 102457 | 1377 → 2082 | 52 → 94 |
| v15 confirmation | 150351 → 244238 | 141109 → 208667 | 4159 → 5084 | 160 → 178 |
| v15 development | 348451 → 378747 | 331931 → 329521 | 7360 → 8700 | 189 → 224 |
| v15 discovery | 102279 → 132480 | 97616 → 120724 | 1224 → 1956 | 50 → 67 |
| v15 holdout | 186165 → 241824 | 175850 → 208822 | 6230 → 6640 | 148 → 204 |
| v15 projects | 128288 → 180301 | 121483 → 144675 | 3087 → 4077 | 97 → 143 |
| v15 replication | 176372 → 221772 | 166488 → 192811 | 4333 → 3658 | 151 → 145 |
| v15 transfer | 97103 → 168155 | 89923 → 124960 | 3967 → 4771 | 126 → 117 |
| v15 unseen | 96593 → 152661 | 90291 → 119758 | 3826 → 3476 | 115 → 128 |
| v15 verification | 96057 → 153917 | 89991 → 119413 | 3288 → 4194 | 100 → 123 |
| v16-default discovery | 110172 → 133607 | 105316 → 119514 | 1461 → 2421 | 78 → 80 |
| v16 confirmation | 160188 → 194857 | 149374 → 165748 | 5219 → 4935 | 138 → 144 |
| v16 development | 342998 → 389925 | 326340 → 338541 | 9057 → 10256 | 231 → 269 |
| v16 diagnostic | 24134 → 29515 | 22879 → 26475 | 579 → 735 | 15 → 27 |
| v16 discovery | 102496 → 102372 | 97753 → 94169 | 1349 → 1643 | 76 → 57 |
| v16 field | 96509 → 192038 | 89816 → 154744 | 3323 → 4976 | 108 → 143 |
| v16 holdout | 185330 → 242458 | 173748 → 201727 | 5208 → 5897 | 160 → 176 |
| v16 origin | 47338 → 53140 | 42784 → 47084 | 1215 → 1104 | 38 → 36 |
| v16 projects | 138105 → 175787 | 130396 → 144362 | 3158 → 3704 | 116 → 132 |
| v16 replication | 143050 → 194314 | 134962 → 167733 | 3238 → 3228 | 111 → 125 |
| v16 transfer | 96130 → 141050 | 89883 → 100558 | 4113 → 4407 | 124 → 129 |
| v16 unseen | 96698 → 135751 | 90346 → 100916 | 3619 → 3618 | 130 → 108 |
| v16 verification | 104488 → 159825 | 98144 → 125552 | 3182 → 3800 | 120 → 128 |
| v17-default discovery | 118159 → 133679 | 113306 → 120671 | 1527 → 2242 | 59 → 70 |
| v17 confirmation | 133431 → 197904 | 124574 → 167646 | 4167 → 4591 | 113 → 138 |
| v17 development | 318563 → 426183 | 303070 → 370799 | 7705 → 9933 | 213 → 284 |
| v17 discovery | 102318 → 127233 | 97594 → 113188 | 1342 → 2326 | 54 → 77 |
| v17 field | 88218 → 143823 | 81675 → 121160 | 3468 → 3790 | 91 → 125 |
| v17 holdout | 185871 → 281759 | 174518 → 246700 | 7197 → 6115 | 176 → 159 |
| v17 projects | 138684 → 198055 | 130033 → 163522 | 3330 → 4096 | 97 → 133 |
| v17 replication | 185882 → 192247 | 175670 → 163979 | 4947 → 3235 | 139 → 97 |
| v17 transfer | 111440 → 172803 | 101689 → 126692 | 4033 → 5325 | 116 → 131 |
| v17 unseen | 88611 → 174838 | 82359 → 137897 | 3985 → 3690 | 103 → 126 |
| v17 verification | 104809 → 135555 | 98250 → 101426 | 3208 → 3773 | 106 → 101 |
| v18-default discovery | 94336 → 116316 | 89743 → 103588 | 1077 → 1963 | 41 → 81 |
| v18 confirmation | 160218 → 189345 | 149374 → 157135 | 5161 → 4737 | 140 → 119 |
| v18 development | 319781 → 448745 | 304557 → 395096 | 7840 → 10229 | 235 → 271 |
| v18 discovery | 94284 → 131067 | 89709 → 114710 | 1297 → 3115 | 70 → 87 |
| v18 field | 88267 → 160298 | 81714 → 131848 | 3627 → 4039 | 100 → 119 |
| v18 holdout | 235336 → 268457 | 222751 → 227964 | 8862 → 6862 | 220 → 176 |
| v18 projects | 138717 → 191738 | 131058 → 148305 | 3017 → 4057 | 94 → 114 |
| v18 replication | 130432 → 201326 | 122712 → 170468 | 3013 → 3227 | 106 → 106 |
| v18 transfer | 98780 → 176721 | 91266 → 129023 | 4171 → 4924 | 111 → 141 |
| v18 unseen | 98967 → 148052 | 91505 → 113096 | 2904 → 3404 | 79 → 108 |
| v18 verification | 104210 → 148107 | 97928 → 112824 | 3441 → 4044 | 89 → 130 |
| v19-default discovery | 94385 → 143690 | 89799 → 128718 | 1980 → 3167 | 58 → 88 |
| v19 confirmation | 128175 → 228055 | 118848 → 189430 | 7383 → 7932 | 162 → 195 |
| v19 development | 405349 → 547282 | 384608 → 494108 | 12660 → 14502 | 301 → 339 |
| v19 discovery | 119307 → 134355 | 114141 → 116070 | 2468 → 3427 | 70 → 87 |
| v19 field | 105667 → 180085 | 98087 → 146673 | 5245 → 6913 | 139 → 167 |
| v19 holdout | 241376 → 309366 | 228386 → 260554 | 8861 → 11247 | 212 → 276 |
| v19 projects | 163992 → 245959 | 155274 → 201505 | 6022 → 7803 | 162 → 204 |
| v19 replication | 174416 → 233987 | 165768 → 195130 | 5624 → 6907 | 158 → 159 |
| v19 transfer | 89532 → 236588 | 82403 → 185799 | 6278 → 7788 | 156 → 181 |
| v19 unseen | 105866 → 172576 | 98216 → 127193 | 7013 → 7657 | 158 → 189 |
| v19 verification | 97218 → 147224 | 90706 → 113623 | 4758 → 6562 | 127 → 154 |
| v20-default discovery | 124085 → 135604 | 116790 → 121826 | 2034 → 3140 | 63 → 83 |
| v20 confirmation | 181038 → 175060 | 169043 → 137774 | 8229 → 8440 | 189 → 184 |
| v20 discovery | 124335 → 132101 | 116885 → 117365 | 2036 → 3223 | 63 → 83 |
| v20 field | 114806 → 172037 | 106471 → 138450 | 5250 → 6894 | 127 → 165 |
| v20 holdout | 280315 → 300687 | 263516 → 256416 | 11265 → 9865 | 255 → 225 |
| v20 projects | 122811 → 205662 | 114725 → 168251 | 5645 → 6057 | 131 → 141 |
| v20 replication | 172495 → 373448 | 161170 → 335978 | 4876 → 7700 | 122 → 196 |
| v20 transfer | 113362 → 163962 | 106508 → 113538 | 6326 → 7176 | 145 → 168 |
| v20 unseen | 97171 → 157836 | 90508 → 120721 | 6714 → 6991 | 145 → 153 |
| v20 verification | 103259 → 153426 | 94733 → 113399 | 4878 → 6141 | 112 → 136 |
| v21-default discovery | 111580 → 121902 | 106452 → 106808 | 2263 → 2946 | 70 → 88 |
| v21 acceptance | 195575 → 336565 | 180545 → 269010 | 11402 → 12737 | 281 → 346 |
| v21 confirmation | 171100 → 277063 | 160543 → 229210 | 7528 → 9069 | 178 → 214 |
| v21 development | 385974 → 438520 | 367448 → 383575 | 12138 → 12995 | 300 → 318 |
| v21 discovery | 112793 → 134212 | 106372 → 120141 | 2058 → 2937 | 64 → 91 |
| v21 field | 113342 → 153643 | 106092 → 125030 | 5333 → 6663 | 133 → 152 |
| v21 holdout | 232630 → 277990 | 218449 → 238611 | 10299 → 9718 | 249 → 236 |
| v21 projects | 138598 → 226576 | 130930 → 181292 | 5749 → 6823 | 144 → 186 |
| v21 replication | 147875 → 311748 | 139409 → 272284 | 5059 → 7039 | 153 → 181 |
| v21 transfer | 98003 → 213367 | 90426 → 161362 | 6432 → 8089 | 167 → 199 |
| v21 unseen | 105313 → 184091 | 98490 → 141652 | 7258 → 7413 | 173 → 185 |
| v21 verification | 113138 → 141731 | 106168 → 103780 | 5290 → 5944 | 150 → 151 |
| v22-default discovery | 120877 → 154020 | 114877 → 138576 | 2902 → 3082 | 97 → 102 |
| v22 acceptance | 186543 → 296131 | 172595 → 236196 | 10624 → 12137 | 283 → 342 |
| v22 confirmation | 174265 → 239703 | 161931 → 199120 | 8328 → 8538 | 213 → 220 |
| v22 development | 442520 → 501802 | 419727 → 446076 | 12369 → 13761 | 316 → 385 |
| v22 discovery | 111832 → 160163 | 106634 → 147796 | 2368 → 2862 | 81 → 98 |
| v22 field | 106151 → 146563 | 98376 → 118538 | 5164 → 6702 | 141 → 155 |
| v22 holdout | 234501 → 364095 | 217604 → 318454 | 10099 → 10605 | 247 → 253 |
| v22 projects | 140027 → 231542 | 131669 → 183622 | 6191 → 6649 | 175 → 181 |
| v22 replication | 149744 → 286712 | 139677 → 253767 | 5180 → 6741 | 134 → 175 |
| v22 transfer | 114309 → 141196 | 106404 → 94193 | 5893 → 7125 | 171 → 174 |
| v22 unseen | 106783 → 138723 | 98973 → 100175 | 6861 → 7016 | 172 → 182 |
| v22 verification | 105021 → 153286 | 98170 → 115617 | 4802 → 5617 | 144 → 170 |
| v23-default discovery | 126333 → 141913 | 116669 → 127636 | 2328 → 2736 | 77 → 90 |
| v23 acceptance | 211457 → 290590 | 197361 → 237350 | 9790 → 10978 | 274 → 326 |
| v23 confirmation | 192193 → 269312 | 179300 → 231227 | 8563 → 9132 | 210 → 253 |
| v23 development | 325485 → 475863 | 307200 → 420135 | 12135 → 14552 | 320 → 357 |
| v23 discovery | 146809 → 108119 | 138569 → 95089 | 2331 → 2790 | 75 → 95 |
| v23 field | 106917 → 166019 | 98752 → 137953 | 5428 → 6820 | 149 → 205 |
| v23 holdout | 256236 → 308602 | 239013 → 262577 | 10411 → 9631 | 268 → 250 |
| v23 projects | 130536 → 213835 | 122568 → 174724 | 6142 → 6543 | 164 → 183 |
| v23 replication | 171023 → 298464 | 160311 → 259503 | 5451 → 7076 | 153 → 191 |
| v23 transfer | 115861 → 192251 | 107998 → 139126 | 6490 → 7722 | 158 → 217 |
| v23 unseen | 97496 → 190562 | 90789 → 148558 | 7071 → 6903 | 197 → 189 |
| v23 verification | 97274 → 166901 | 90392 → 128201 | 4850 → 6291 | 145 → 152 |
| v24-default discovery | 122392 → 140883 | 114865 → 127595 | 2162 → 2956 | 65 → 102 |
| v24 acceptance | 195813 → 306713 | 181616 → 243955 | 10717 → 11238 | 285 → 283 |
| v24 confirmation | 194136 → 221232 | 182777 → 181709 | 8539 → 9410 | 204 → 221 |
| v24 development | 352239 → 541883 | 332187 → 479927 | 12303 → 15805 | 313 → 384 |
| v24 discovery | 119749 → 128034 | 114569 → 114373 | 1991 → 3167 | 77 → 85 |
| v24 field | 106123 → 153525 | 98309 → 121049 | 5246 → 5971 | 129 → 168 |
| v24 holdout | 206204 → 299418 | 191801 → 253739 | 8619 → 10628 | 199 → 252 |
| v24 projects | 173778 → 300321 | 162814 → 252383 | 6139 → 7349 | 151 → 195 |
| v24 replication | 249327 → 336129 | 237688 → 296492 | 7290 → 8645 | 202 → 218 |
| v24 transfer | 107426 → 192350 | 99871 → 139507 | 6787 → 7490 | 169 → 178 |
| v24 unseen | 89132 → 176144 | 82831 → 134489 | 6611 → 8272 | 174 → 181 |
| v24 verification | 88999 → 206122 | 82236 → 159928 | 5127 → 6836 | 133 → 170 |
| v25-default discovery | 103469 → 137357 | 98493 → 122220 | 2064 → 3428 | 73 → 91 |
| v25 acceptance | 185931 → 390196 | 172435 → 317449 | 10574 → 12654 | 267 → 329 |
| v25 confirmation | 171674 → 260493 | 160962 → 216412 | 7893 → 10432 | 188 → 234 |
| v25 development | 391324 → 542861 | 371332 → 480870 | 11571 → 15667 | 276 → 350 |
| v25 discovery | 119406 → 132441 | 114229 → 119749 | 2250 → 2875 | 65 → 76 |
| v25 field | 106378 → 175968 | 98521 → 140889 | 5492 → 6738 | 126 → 151 |
| v25 holdout | 224042 → 293391 | 208138 → 247419 | 8697 → 10261 | 200 → 283 |
| v25 projects | 147554 → 244240 | 138864 → 200992 | 5856 → 7297 | 138 → 199 |
| v25 replication | 180923 → 316879 | 169781 → 278079 | 5319 → 7168 | 153 → 187 |
| v25 transfer | 98850 → 221314 | 91344 → 159987 | 6206 → 7827 | 166 → 181 |
| v25 unseen | 80858 → 210366 | 74530 → 167948 | 6437 → 7683 | 161 → 170 |
| v25 verification | 104734 → 188112 | 98054 → 144282 | 4946 → 6799 | 117 → 165 |
| v26-default discovery | 120845 → 116421 | 114861 → 101686 | 2714 → 3042 | 83 → 95 |
| v26 acceptance | 202865 → 409542 | 188488 → 326644 | 10939 → 12840 | 265 → 320 |
| v26 confirmation | 163141 → 203422 | 152782 → 162802 | 7805 → 8851 | 189 → 203 |
| v26 development | 379301 → 473227 | 360768 → 412749 | 12410 → 14272 | 298 → 344 |
| v26 discovery | 103508 → 127434 | 98483 → 113475 | 1975 → 3082 | 65 → 81 |
| v26 field | 115616 → 168217 | 107011 → 130312 | 5731 → 6921 | 142 → 165 |
| v26 holdout | 272329 → 370957 | 256536 → 320440 | 9211 → 10858 | 222 → 250 |
| v26 projects | 131063 → 254829 | 122865 → 206325 | 5518 → 6795 | 148 → 159 |
| v26 replication | 167717 → 363249 | 158509 → 320369 | 5221 → 8029 | 150 → 189 |
| v26 transfer | 116069 → 193531 | 107218 → 136464 | 6336 → 6986 | 160 → 188 |
| v26 unseen | 97368 → 178048 | 90728 → 131274 | 8041 → 6661 | 183 → 185 |
| v26 verification | 88597 → 139996 | 82200 → 102714 | 4493 → 5760 | 125 → 132 |
| v27-default discovery | 132386 → 143716 | 124723 → 128078 | 2572 → 3345 | 75 → 90 |
| v27 acceptance | 159942 → 371766 | 147957 → 289949 | 9784 → 12918 | 225 → 297 |
| v27 challenge | 80227 → 193519 | 74078 → 148147 | 4370 → 5871 | 106 → 134 |
| v27 development | 408507 → 524705 | 386739 → 464315 | 12823 → 14357 | 306 → 335 |
| v27 discovery | 111440 → 120949 | 106392 → 105379 | 2247 → 2929 | 65 → 82 |
| v27 holdout | 243521 → 255342 | 227141 → 211974 | 9640 → 9494 | 223 → 214 |
| v28-default discovery | 111759 → 134972 | 106496 → 118420 | 2276 → 2757 | 68 → 72 |
| v28 acceptance | 178835 → 414192 | 164531 → 334189 | 10348 → 12599 | 278 → 301 |
| v28 challenge | 96704 → 185962 | 90330 → 144614 | 4233 → 5770 | 103 → 145 |
| v28 confirmation | 181380 → 236097 | 169181 → 190401 | 8048 → 9296 | 202 → 215 |
| v28 development | 447424 → 439220 | 425417 → 383626 | 13126 → 12073 | 323 → 295 |
| v28 discovery | 127624 → 131116 | 122326 → 117618 | 2217 → 2895 | 68 → 77 |
| v28 field | 113559 → 194383 | 106170 → 157886 | 5230 → 7193 | 136 → 171 |
| v28 holdout | 265423 → 292678 | 250852 → 246757 | 9984 → 9869 | 240 → 231 |
| v28 projects | 155959 → 244222 | 146740 → 188708 | 6306 → 7572 | 158 → 172 |
| v28 replication | 167002 → 293045 | 156501 → 254245 | 5319 → 6741 | 139 → 180 |
| v28 transfer | 118880 → 180578 | 107656 → 128937 | 6884 → 6422 | 157 → 170 |
| v28 unseen | 88758 → 144629 | 83169 → 102959 | 6273 → 6823 | 155 → 161 |
| v28 verification | 113161 → 148861 | 106244 → 102725 | 5066 → 5941 | 123 → 145 |
| v29-default discovery | 113404 → 123421 | 106331 → 108663 | 2100 → 2920 | 62 → 98 |
| v29 acceptance | 188499 → 358626 | 173911 → 280278 | 9670 → 12823 | 252 → 306 |
| v29 challenge | 88590 → 179260 | 82294 → 136203 | 4811 → 5614 | 113 → 134 |
| v29 confirmation | 160447 → 213804 | 147266 → 168980 | 8747 → 9177 | 197 → 214 |
| v29 development | 381243 → 518888 | 363328 → 453784 | 12411 → 14635 | 296 → 333 |
| v29 discovery | 103483 → 111295 | 98388 → 97176 | 2148 → 3288 | 72 → 92 |
| v29 field | 115107 → 153252 | 106643 → 116662 | 6006 → 6178 | 135 → 143 |
| v29 holdout | 237716 → 322088 | 221092 → 276661 | 8750 → 9405 | 212 → 216 |
| v29 independent | 219079 → 357808 | 205432 → 282617 | 8863 → 13134 | 247 → 316 |
| v29 projects | 148347 → 231720 | 139692 → 182754 | 5776 → 7362 | 154 → 199 |
| v29 replication | 171796 → 407153 | 160086 → 363927 | 5640 → 8651 | 172 → 224 |
| v29 transfer | 123634 → 203957 | 115794 → 145367 | 6231 → 7384 | 164 → 182 |
| v29 unseen | 122078 → 160937 | 114672 → 114608 | 7028 → 6775 | 179 → 185 |
| v29 verification | 80160 → 179232 | 74067 → 137485 | 4466 → 6304 | 104 → 146 |
| v30-default discovery | 119920 → 125786 | 114622 → 109377 | 2362 → 3133 | 71 → 91 |
| v30 acceptance | 211381 → 403318 | 196726 → 317567 | 10459 → 12434 | 289 → 315 |
| v30 challenge | 80150 → 175965 | 74044 → 132886 | 4283 → 6246 | 104 → 158 |
| v30 confirmation | 185446 → 230191 | 170727 → 184346 | 8882 → 9350 | 208 → 249 |
| v30 development | 424454 → 406768 | 403990 → 347602 | 12841 → 11982 | 335 → 302 |
| v30 discovery | 111726 → 159323 | 106564 → 143418 | 2063 → 3077 | 69 → 88 |
| v30 field | 106570 → 188891 | 98545 → 146579 | 5200 → 7412 | 132 → 175 |
| v30 holdout | 265924 → 312695 | 247171 → 264417 | 11067 → 9611 | 292 → 248 |
| v30 independent | 227086 → 371914 | 213570 → 293584 | 9382 → 12378 | 274 → 313 |
| v30 projects | 158084 → 202456 | 147244 → 151803 | 6401 → 7107 | 194 → 184 |
| v30 release | 64559 → 188529 | 58286 → 140305 | 4290 → 6175 | 124 → 166 |
| v30 replication | 169609 → 335599 | 158715 → 287003 | 5460 → 7006 | 155 → 193 |
| v30 transfer | 89107 → 218889 | 82428 → 161331 | 6099 → 7211 | 166 → 184 |
| v30 unseen | 105547 → 178973 | 98948 → 125905 | 6977 → 8144 | 243 → 217 |
| v30 verification | 132320 → 185129 | 122740 → 133671 | 4947 → 6492 | 136 → 159 |
| v31-default discovery | 129461 → 135898 | 122378 → 119699 | 2524 → 2971 | 74 → 80 |
| v31 acceptance | 194866 → 407166 | 180661 → 317743 | 10687 → 13081 | 279 → 336 |
| v31 challenge | 88211 → 151573 | 81935 → 104984 | 4397 → 6098 | 113 → 165 |
| v31 confirmation | 174925 → 232458 | 161229 → 185928 | 8846 → 8657 | 232 → 205 |
| v31 development | 366916 → 463442 | 347141 → 397982 | 12491 → 13305 | 330 → 315 |
| v31 discovery | 120319 → 114170 | 114769 → 97319 | 2190 → 3085 | 67 → 84 |
| v31 field | 106110 → 193609 | 98301 → 150234 | 5211 → 6821 | 122 → 185 |
| v31 holdout | 221543 → 250232 | 207957 → 205787 | 8523 → 9339 | 224 → 216 |
| v31 independent | 201839 → 419084 | 189295 → 335134 | 9779 → 12118 | 242 → 350 |
| v31 projects | 156330 → 273840 | 147177 → 215861 | 6195 → 6750 | 163 → 178 |
| v31 release | 106793 → 164330 | 99026 → 120907 | 4846 → 5726 | 138 → 143 |
| v31 replication | 174033 → 323887 | 162728 → 276112 | 5770 → 7800 | 184 → 206 |
| v31 transfer | 125132 → 179926 | 115983 → 117650 | 6584 → 7481 | 161 → 201 |
| v31 unseen | 97434 → 154523 | 90858 → 105104 | 6590 → 7229 | 160 → 178 |
| v31 validation | 114326 → 144626 | 107058 → 105428 | 5833 → 6478 | 137 → 147 |
| v31 verification | 104912 → 161918 | 98157 → 115908 | 4702 → 5800 | 149 → 135 |
| v32-default discovery | 121449 → 129122 | 114734 → 112362 | 2387 → 3440 | 70 → 116 |
| v32 acceptance | 193043 → 397877 | 179891 → 309075 | 10251 → 13092 | 247 → 348 |
| v32 challenge | 121217 → 198478 | 114360 → 149810 | 5082 → 5875 | 144 → 144 |
| v32 confirmation | 198106 → 244684 | 182106 → 194245 | 9700 → 9351 | 231 → 239 |
| v32 development | 344835 → 566621 | 325125 → 498526 | 11397 → 14767 | 306 → 358 |
| v32 discovery | 119351 → 140046 | 114180 → 123277 | 2267 → 2855 | 99 → 110 |
| v32 field | 113862 → 159998 | 105887 → 119352 | 5787 → 6768 | 154 → 177 |
| v32 projects | 148090 → 242583 | 139385 → 193001 | 5643 → 6484 | 162 → 193 |
| v32 release | 72985 → 166377 | 66520 → 117777 | 4108 → 6057 | 112 → 156 |
| v32 reserve | 64594 → 133009 | 58466 → 95665 | 5882 → 7523 | 128 → 163 |
| v32 transfer | 114237 → 259205 | 106531 → 194999 | 6399 → 7973 | 164 → 207 |
| v32 validation | 97536 → 164259 | 90621 → 123520 | 5409 → 6908 | 151 → 173 |
| v33-default discovery | 129412 → 143576 | 123041 → 129654 | 2961 → 2959 | 98 → 106 |
| v33 challenge | 96395 → 217108 | 89980 → 168023 | 4454 → 5913 | 130 → 176 |
| v33 confirmation | 195849 → 226180 | 181998 → 180630 | 9270 → 8501 | 217 → 213 |
| v33 discovery | 112295 → 132935 | 106595 → 115962 | 2219 → 3069 | 89 → 84 |
| v33 release | 106564 → 154529 | 98911 → 106928 | 4974 → 6388 | 156 → 156 |
| v33 reserve | 48012 → 135044 | 42240 → 95902 | 5551 → 6434 | 158 → 156 |
| v33 transfer | 125021 → 241679 | 116104 → 171775 | 7168 → 7826 | 167 → 215 |
| v33 validation | 114038 → 177142 | 106790 → 125185 | 6050 → 6757 | 162 → 194 |
| v34-default discovery | 103640 → 153499 | 98522 → 139012 | 2393 → 3363 | 92 → 118 |
| v34 challenge | 96339 → 175233 | 89886 → 123540 | 4596 → 5937 | 129 → 179 |
| v34 confirmation | 181576 → 246214 | 169459 → 196031 | 9021 → 8834 | 229 → 228 |
| v34 discovery | 121761 → 141545 | 115316 → 123706 | 2524 → 3066 | 103 → 105 |
| v34 practice | 129809 → 358942 | 121878 → 303261 | 5718 → 8590 | 155 → 241 |
| v34 release | 72997 → 194965 | 66521 → 148790 | 4304 → 6221 | 125 → 170 |
| v34 validation | 97445 → 153274 | 90517 → 107199 | 6033 → 6243 | 179 → 161 |
| v35-default discovery | 119353 → 151962 | 114222 → 134190 | 2270 → 3415 | 71 → 91 |
| v35 discovery | 133311 → 144476 | 125419 → 128805 | 2521 → 3206 | 73 → 87 |
| v35 followup | 72540 → 134576 | 68299 → 100049 | 2176 → 3671 | 60 → 88 |
| v35 practice | 146646 → 198241 | 138033 → 146410 | 6092 → 7455 | 141 → 168 |
| v35 release | 81162 → 162589 | 74494 → 114651 | 4330 → 6138 | 127 → 138 |
| v35 validation | 97335 → 169954 | 90447 → 124862 | 6251 → 6663 | 141 → 152 |
| v36-default discovery | 119547 → 138110 | 114094 → 120901 | 2440 → 3142 | 75 → 82 |
| v36 discovery | 113416 → 134626 | 106686 → 117129 | 1888 → 2898 | 68 → 84 |
| v36 practice | 129936 → 265254 | 121974 → 212794 | 5346 → 7946 | 134 → 186 |
| v36 release | 107897 → 190261 | 99916 → 130606 | 4946 → 6413 | 121 → 150 |
| v37-default discovery | 111286 → 124422 | 106304 → 109333 | 2096 → 3048 | 95 → 80 |
| v37 discovery | 111586 → 152426 | 106520 → 135730 | 2424 → 3212 | 71 → 89 |
| v37 practice | 154980 → 253625 | 146452 → 201175 | 5442 → 7666 | 136 → 192 |
| v37 release | 116372 → 137329 | 108244 → 96908 | 4774 → 5430 | 123 → 129 |
| v37 scope | 89383 → 155785 | 84421 → 124475 | 4257 → 5130 | 101 → 118 |
| v38-default discovery | 103042 → 132308 | 98226 → 110400 | 2031 → 3174 | 64 → 85 |
| v38-default finalist | 73375 → 225272 | 68736 → 182797 | 3641 → 6130 | 85 → 139 |
| v38-default practice | 146408 → 242399 | 138000 → 188624 | 5539 → 8667 | 138 → 193 |
| v38 discovery | 124918 → 141580 | 117185 → 123693 | 2160 → 2951 | 67 → 87 |
| v38 finalist | 73230 → 174324 | 68620 → 133214 | 3795 → 5875 | 88 → 129 |
| v38 practice | 138247 → 216684 | 129924 → 172847 | 5606 → 7309 | 136 → 169 |
