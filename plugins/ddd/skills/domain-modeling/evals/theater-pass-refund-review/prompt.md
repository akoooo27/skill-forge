A theater festival sells a package that carries a paid balance across multiple screenings. Staff may issue partial refunds in integer cents. Each refund must be positive and cumulative refunds cannot exceed the amount paid. Finance needs each issued amount, and the UI must still display the old boolean field refunded, which has always meant fully refunded. This release has one synchronous writer, no provider calls, and nullable history on old rows. In the legacy data, refunded=true means the whole package was refunded in one transaction and original amountPaid is available. Review this pseudocode and suggest a minimal model, operation, and legacy mapping.

    refund(pass, cents) { if (pass.refunded) throw Error(); if (cents > pass.amountPaid) throw Error(); pass.refunded = true; pass.lastRefund = cents; }

Answer in at most 360 words.
