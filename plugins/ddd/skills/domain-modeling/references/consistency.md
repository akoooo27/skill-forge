# Test the promise at commit

Separate “request recorded” from “place guaranteed.” Delayed work is valid only if the business permits the intermediate state, including its duration and what others may do meanwhile. A later reversal cannot satisfy a promise that must never be broken.

## Make the conflict real

Write two commands that pass against the same old state. Name the **shared** row, key, stream or predicate that makes both successes impossible. Enumerate every writer, including release, administration and imports. Choose one mechanism sufficient for all writers. Explain any second guard by the gap it closes. Check the actual store, isolation level and conflict behavior. [K13]

| Rule | Possible enforcement | Trap |
|---|---|---|
| At most one active assignment | Unique key on the actual scope of active claims or a separate active-claim table | Two absent-row checks lock nothing in many stores. Include tenant, status and null semantics. |
| Nonnegative availability | Guarded update of the common balance, or expected-version update with re-evaluation | A version on each new claim protects different rows. |
| No overlap | Store-supported exclusion rule, serializable predicate with retry, or lock a stable resource row before checking intervals on fresh authoritative state | Unique starts miss partial overlaps. For half-open ranges use `start < otherEnd && otherStart < end` and require positive duration. |
| All requested resources or none | Acquire every required guard in stable order within one transaction, validate the complete set and roll back the whole change on failure | Missing rows, stale snapshots, partial allocation, and releasing the old claim before a move succeeds. |

Prove release by acquiring the same resource again under a different claim. For example, keep the booking and its receipt for history and store only current allocations in a table keyed by resource and time. In one transaction verify the current owner, cancel the booking and delete its exact allocations. Even when the next booking has the same customer and slot, a delayed confirmation or cancellation of the first booking must fail. Match the booking ID in the write. The slot key arbitrates occupancy and the booking ID selects the particular promise. Merely changing a status on a row still covered by an unconditional unique index leaves the key occupied. Where supported, a unique index filtered to active rows also works. Choose one design.

When editing a reservation, compare against other claims, excluding the exact row being replaced. Try a move that overlaps only itself and a move that also conflicts with a neighbor. Preserve the original claim if the move fails.

Choose one quantity and direction. With a limit of 8 and 7 in use, admitting one requires used < 8 and increases used to 8. Equivalently, check remaining > 0 and decrease remaining from 1 to 0. Mixing one predicate with the other update breaks the rule.

For example, validate positive units and use a unique bin key. In one transaction execute

```sql
UPDATE bin SET available = available - :units
WHERE bin_id = :id AND available >= :units;
```

Require one affected row before inserting the claim and committing. With one unit, the second writer must wait and fail the predicate or abort. If inserting the claim fails, rollback restores stock. Test two independent connections at the last unit, then reconnect and inspect **both** count and claims. Verify the provider's semantics. A cached check can help display availability but cannot authorize the claim.

With optimistic conflicts reload and rerun the decision, bounded by the command's semantics and retry budget. Return conflict when the caller must reconfirm. Never overwrite with a stale computed result. A transaction spanning local records can be a simple transaction script. Khononov's aggregate pattern commits one aggregate instance per transaction [K13]. Distinguish that restriction from other local transaction designs.

## When time decides

Which instant controls eligibility — receipt, decision, durable acceptance or later use? Ask what happens exactly at the boundary. If expiry is the first invalid instant, require decision time strictly before it. If the last instant is included, say so explicitly. A legacy comparison establishes existing behavior only.

Try a request received just before expiry that waits for a lock until after expiry. A timestamp supplied by the client, sampled before waiting or fixed at transaction start can be stale. Check authoritative time and expected state together at the agreed decision point. Verify the store's clock semantics. A write-time check cannot by itself guarantee commit before a deadline. If that stronger promise is required, establish how the store enforces it or flag the gap. Exercise just before, exactly at and after expiry, including a stale owner changing the same record.

## Does a retry need its own record?

Different commands competing for capacity need a shared guard. Repeated delivery of one command needs a stable identity. A promise to return the original decision may also require a stored result. Establish which problems exist before designing for them.

For example, a permit can be printed once per approved revision. If the printer reliably deduplicates by key and returns the original job ID, reuse the permit and revision as that key. Save the result against that revision, and retry the identical job after a lost reply. A fresh request ID per click would allow duplicate jobs. No separate command table is needed here.

### Can a duplicate slip past the limit?

Suppose a job uses four credits and eight remain. Two workers see the same job pending. Even a correct conditional debit of four can succeed twice. The second worker must wait on the job **before** checking pending, or lose a conditional state update with a full transaction rollback. In the latter case read the winner’s result after rollback. Commit the job and debit together. Verify one completed job and four credits remaining. Run the distinct-job race separately with only four credits. Now two job locks do not conflict and the shared balance must decide.

## What survives a refusal?

A credit request for 20 arrives when only 10 remain. The caller loses the response. Another transaction adds 15. Should a retry of the original request now succeed?

If the caller is entitled to the original decision, claim the request key before checking the balance. On insufficient credit, save the refusal and commit **without** debiting. The retry returns that refusal even with 25 available. A new request may use the 25. If re-evaluation is intended instead, describe that contract explicitly. An aborted transaction leaves no durable decision. On an uncertain commit, resolve by key before acting again. Check that a concurrent copy waiting on the same key sees the winner's result.

Check every early return. Suppose a first request opens a case. A second request with its own ID finds that case still open and gets the same case number. If its response is lost and the case closes, replaying the second ID must still find that outcome when repeatability is required. Storing just the opening ID on the case loses the second decision. Bind both IDs to their respective outcomes. If only successful writes require replay, avoid inventing a permanent refusal policy.

## What did the other party confirm?

A carrier accepts a dispatch request, then reports that collection failed. The request was delivered, yet the parcel is still here. Track which promise each acknowledgment discharges. A status query may prove receipt without proving collection. Show the last confirmed fact and who can resolve uncertainty. Require evidence of the promised outcome before declaring it complete. If “accepted” is the provider’s final guarantee, say so explicitly. Otherwise keep the outcome open. Test a late acknowledgment after confirmed completion and a repeated callback for the same operation. Provider deduplication does not order local writes. Suppose one worker records a definitive rejection that requires staff review. A second worker times out and blindly writes “unknown”, making the job eligible again. Keep the unresolved state on timeout, or guard every update against the current persisted state, for example with a conditional write on the same operation while it is still unresolved. If the guard fails, read and respect the winner.

## Reservations, retries and effects

- A hold consumes capacity. For example, a held unit can become confirmed or released exactly once. If expiry wins, a new hold can claim the unit. If confirmation wins, the expiry command becomes a no-op. Give it an owner, an authoritative deadline and a fresh ID on replacement. If IDs must be reused, distinguish generations. Guard confirm, release and expiry against the current state and identity at the deciding instant. Specify the equality case. Late payment for a replaced hold needs its own resolution. A delayed timeout cannot free the new owner's place.
- When a caller needs request-level replay, bind a stable command ID to caller scope and normalized intent. Claim it uniquely **with** the protected mutation and result. Replay the same receipt after a lost response. Reject different intent under that ID. Deduplication and a balance guard solve different races. Retain identity through the replay horizon.
- A domain event names a significant past fact [K16]. Internal handlers may update state in the same transaction if the chosen boundary allows it. For external consumers translate to a stable integration contract with event identity and relevant version. Publishing before commit can announce a rollback. Sending after commit alone can lose an event. Commit outgoing intent with state, then relay durably with retry [K17]. A crash after send can duplicate delivery. Atomically record consumption with the receiver's local effect. Handle sequence gaps when order matters.
- In a review follow the relay query, state transitions and scheduling. If a sender changes ready to sending, then crashes, a poller selecting only ready will skip that row. Verify who reclaims stalled attempts and how late completions are fenced. When the shown retry query excludes that state, replaying the same query leaves the row stranded. Describe duplicate delivery as conditional on a separate recovery mechanism. A durable log alone proves neither eventual publication nor safe retries.
- At a remote boundary, persist intent before dispatch. A timeout leaves the outcome unknown. Reuse a provider key only within proven scope and retention. Serialize allowances against the same obligation, counting both settled and unresolved claims. Keep pending amounts reserved. A paused worker can wake after the key expires. For a hard no-duplicates promise, permit an ambiguous retry only if the receiver rejects stale requests or a proven end-to-end delivery bound keeps every arrival inside the deduplication window. A local lease or clock check before sending cannot ensure this. Without that guarantee, block even same-key retries. Stopping new jobs cannot recall an earlier send. Establish that no old request can arrive before treating missing settlement as proof of failure. Reconcile by authoritative lookup, settlement or manual evidence before releasing, compensating or reissuing. A local deduplication record cannot settle an uncertain remote call.
- For independent work, a saga can issue compensations. A process manager tracks and chooses the next action [K18]. Define pending, completed and stuck outcomes, retry ownership, escalation and what happens if compensation itself fails. Compensation is another fallible business action. Recheck whether an intermediate observation would invalidate this approach.

### Test the last safe arrival

A printing partner remembers a job key for one hour from acceptance. You sent at 09:00, lost the reply and never learned the acceptance time. Count conservatively from 09:00, the earliest possible acceptance. A repeat sent at 09:59 could arrive at 10:01 and print twice. Checking a local deadline before sending cannot prevent this. If repeats are forbidden, use status lookup without resending. A retry needs receiver enforcement of an absolute cutoff or a proven arrival bound strictly inside the window. Silence after expiry proves nothing about the original job.
