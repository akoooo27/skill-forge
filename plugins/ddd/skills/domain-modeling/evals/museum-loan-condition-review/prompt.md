A museum can release a crate only after two distinct conservators sign the exact current condition report. Correcting a report creates a new revision. The prior report and its signatures must remain visible for audit. This is the current pseudocode:

correct(text): report.text = text
sign(person): signedBy.add(person)
release(): if len(signedBy) >= 2: state = 'released'

Review the domain behavior and show a small corrected design. Assume all callers of sign are authenticated conservators.
