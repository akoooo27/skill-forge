# Give a rule an owner

Start with an example of an invalid state. Identify the smallest set of facts that must agree immediately to rule it out. A screen graph often includes much more. [K12] [K13]

## Identity and values

If two instances with the same attributes can be different things, or the business follows one through change, identify the entity with a stable key and scope. A serial number might be unique only within a manufacturer. Decide how unsaved objects compare before generated IDs exist. Keep mutable attributes out of identity and hash keys.

If substitution preserves every relevant decision, use a value. Include every meaningful component in equality, hashing and comparisons. Ten in one currency cannot silently replace ten in another. Matching an incomplete equality function by dropping a unit from the hash can restore a technical contract while preserving a business defect. Equal values need equal hash codes. Unequal values may collide. Test substitution in a real price lookup. Define precision, rounding, unit conversion and canonicalization from policy. Validate before construction, replace whole values and prevent mutation through nested references. A typed value earns its cost when it prevents a mix-up or owns behavior [N2].

## Aggregate test

- For each command, list current facts, guard, permitted change, rejected state and invariant after commit. Replace a fact with yesterday's value. If the result becomes forbidden, protect that dependency at the same decision point. If only a display is stale, keep it outside.
- Pick the root as the sole public mutation path. Include children whose lifecycle and correctness depend on it. Keep independent histories outside and refer by identity. Preserve a snapshot when the decision used a specific historical value. A related current address and an address used for a shipment answer different questions.
- Protect the entire change at storage too. A version on an untouched parent cannot catch independent child inserts. If different roots need simultaneous writes, revisit the boundary or explicitly choose a different transactional implementation. See [consistency](consistency.md).
- Test whether the aggregate is too large. Would two unrelated commands contend on it? Extract independent work only if stale reads across that split remain valid. A hot shared invariant still needs a shared guard.

## Place behavior

A constructor can enforce local validity. A named factory clarifies competing creation paths with similar arguments [N1]. Keep loading distinct from creation so hydration cannot raise a second creation event. A value handles its calculations. The root checks lifecycle permissions. A stateless domain service can compute a rule spanning several inputs when no object naturally owns it [K14]. A service name confers no atomicity.

An application service obtains trusted identity, time and versions, loads state, calls the decision, persists and maps outcomes [K15]. A repository can hide loading and saving a complete root with its expected version. Use existing persistence facilities when adequate. A repository per table invites child updates outside the guard. Keep transport objects and external client calls out of state transitions.

Example. A packing slip can be corrected while open. Sealing freezes the included items. Compute the proposed contents and validate all quantities before changing any line or recording an event. Returning a read-only list of mutable lines still lets someone edit a sealed slip. Try a retained input reference as well as a returned one.

## Complete evidence for a decision

Suppose a final score requires all scheduled judging rounds. A loop over the returned scores misses an entire round when its results file never arrived. Take the expected rounds from the schedule and match each one to the required observations. Check identity, version, units and exact time bounds where relevant. Verify intermediate transitions if the rule concerns the whole sequence. A correct final value can conceal a forbidden intermediate change.

When completeness is required, exercise one missing boundary, an entirely absent group and an unexpected duplicate. Report the exception before publishing any partial result. If estimates are authorized, label them and retain the basis for the estimate. These checks are engineering applications of the business rule.

## Preserve the smallest permitted change

Derive precision in the unit actually stored. Suppose a length is valid to one micrometre. In millimetres the increment is 0.001. In metres it is 0.000001. A three-place limit applied after conversion to metres rejects legitimate values. Use an exact representation and test one permitted step, one finer step, an equivalent reading expressed in the other unit and an unknown unit. Check numeric representability separately from any rule about the spelling of the input.

If every reading must be nondecreasing, endpoints alone do not suffice. For example, 10, 17, 15, 22 ends higher than it starts. Compare each adjacent pair in order and report the decrease before accepting the result.

## Recurring work

A recurring workshop uses the same room every week. A problem with the room and a problem with Tuesday's session have different lifetimes. When staff need one issue per affected session, use the session identity to find or create it. Two people reporting the same problem in that session find the same issue. The next session can have another open issue even before this one closes. Keep a history of individual reports only when the user needs something distinct from each one. Trace lookup, insert, updates, migration and display against the same identity.

## Evaluate the rule in force

A venue grants a club access to the workshop from April 1. In March it also schedules access to the garden from June 1, then to the roof from May 1. Each grant adds a location. For an April visit, even a query in July should return only the workshop. A March visit has no access under these grants. On May 1 the roof joins the workshop.

Keep the terms for each grant and the instant it takes effect. Distinguish a correction to what was recorded from a change in permission. If retroactive grants are forbidden, compare each effective instant with its own authorization time. Enforce any rule about simultaneous changes separately. Do not reject the May grant simply because June was scheduled first. If changes replace earlier terms, use the applicable replacement instead of combining the grants.

For additive permissions that begin on authorization, the first guard belongs inside the query. Read each addition from the authorized document. Do not accept a separate list of additions that can disagree with it.

```text
locations_at(pass, visit):
    if visit < pass.starts_at: return empty_set
    places = copy(pass.original_places)
    for grant in pass.approved_additions:
        if grant.effective_at <= visit:
            places.add_all(grant.places)
    return places
```

### Overlap and continuous coverage are different questions

Two sessions from 09:00 to 10:00 and from 10:00 to 11:00 share no instant when ends are excluded. But someone covered by both has no interruption at 10:00. To find when current coverage ends, start with all applicable grants covering the requested instant. If none qualify there is no current end. Otherwise extend the farthest end through every applicable interval starting at or before that end, in start order. Stop at a gap. Ignore revoked or unrelated grants throughout. Removing the second grant in the example moves the end back to 10:00.
