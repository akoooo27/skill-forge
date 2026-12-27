A ceramics factory packs tile into cartons. One carton may combine tiles from several kiln lots and inventory must retain exactly how many tiles from each lot went into each carton. Every lot has a nonnegative available quantity. A packing request may mention the same lot more than once, and each supplied quantity must be a positive integer. A failed pack must change no inventory and create no carton. Physical packing happens only after the service returns success. Storage supports one transaction across the affected lots and the carton record, and simultaneous requests may use the same lots. Review this Python-like code and give a compact replacement design or pseudocode.

```python
def pack(carton_id, picks):
    packed = {}
    for lot_id, qty in picks:
        lot = lots.get(lot_id)
        if lot.available < qty:
            raise InsufficientTiles(lot_id)
        lot.available -= qty
        lots.save(lot)
        packed[lot_id] = qty
    cartons.insert(carton_id, packed)
```

Explain concrete failures and the boundary that protects the business rules. Answer in at most 360 words.
