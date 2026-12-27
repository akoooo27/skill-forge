Review this seed-bank checkout rule. Each withdrawal can use at most the available quantity from one accession. An accession under a withdrawal hold must reject withdrawals. Staff can place holds even when the accession has no seeds. The repository saves changes within one transaction per command, and commands for the same accession are serialized. Here is the domain code:

class Accession:
    available: int
    on_hold: bool

    def withdraw(self, qty):
        self.available -= qty
        if self.on_hold or qty <= 0 or self.available < 0:
            raise InvalidWithdrawal()

    def place_hold(self):
        if self.available > 0:
            self.on_hold = True

Point out the business behavior problems and sketch a minimally corrected version. Invalid requests should leave the object untouched. Keep it under 360 words.
