# Reverse only what failed

An internal .NET invoicing team moved a frequently edited feature into a separate deployable service. After six weeks, releases are slower because every invoice change crosses a new network boundary; the team still needs to keep the feature’s independently owned data and a reliable audit trail. Invoices can be amended during the move. An older background process can retry an amendment after the new code has accepted it. A second service in the same release has stable independent scaling needs and is working well.

Propose a reversible next step for the troubled feature. State what you would retain, what you would move back or simplify, how you would protect data and audit correctness during the transition, and one signal that would justify stopping or reversing the change. Address deployment and ownership boundaries, the retry overlap and how to detect a lost or duplicated amendment. Under 250 words; multiple designs are viable.
