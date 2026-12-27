An instrument repair shop requires customers to approve the current estimate revision before work starts. Any revision, even a price decrease, requires fresh consent. The shop needs to retain every approval with its revision and timestamp. Once work starts, the approved estimate is fixed for this workflow. Review the following single-writer model and sketch corrected state and transitions.

    revise(total):
        self.total = total
        self.approved = self.approved and total <= self.previous_total
        self.previous_total = total
    approve(): self.approved = True
    start():
        if self.approved: self.started = True

The caller can hold a stale estimate on screen. Keep your answer under 360 words.
