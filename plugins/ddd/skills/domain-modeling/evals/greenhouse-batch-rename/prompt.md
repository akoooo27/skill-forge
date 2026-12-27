A commercial greenhouse uses a batch's unique printed label as its identifier. Staff legitimately rename labels to correct typos. A live tag lookup by the new label should work immediately and the old label is no longer an alias. Inspection reports must show the label as printed on inspection day, even after renames. Existing inspections store the label at inspection time. For historic labels that no longer match a batch, no reliable batch linkage survives. Review and refactor the core represented by the pseudocode below. Labels are unique among current batches, current labels may be reused after a rename, and assignment can be serialized transactionally. Give a small revised model and rename flow, plus a safe treatment of historic inspection records.

    rename(oldLabel, newLabel) { batches[newLabel] = batches[oldLabel]; delete batches[oldLabel]; for (inspection of inspections) if (inspection.batchLabel == oldLabel) inspection.batchLabel = newLabel; }

Answer in at most 360 words.
