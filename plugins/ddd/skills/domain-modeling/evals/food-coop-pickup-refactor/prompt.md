Refactor this food co-op pickup rule into a small domain API. A bundle can be collected once or marked no-show once, and either result is terminal. The same collection receipt may be retried and must return success without another inventory deduction. A different receipt after collection must be rejected. This code runs in a transaction and takeStock subtracts from stock in that transaction. Assume calls are serialized.

collect(receipt):
  takeStock(bundle.items)
  bundle.state = 'collected'
  bundle.receipt = receipt
noShow():
  bundle.state = 'no-show'

Show pseudocode for both operations.
