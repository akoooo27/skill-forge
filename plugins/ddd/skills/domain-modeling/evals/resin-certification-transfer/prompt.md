Review this proposed warehouse domain method. Each certified resin source lot tracks issued integer kilograms and may supply multiple destinations. Each destination has one room-temperature capacity and may accept multiple transfer lines, but every line in that destination must use the same certificate ID. A completed transfer must create an immutable record with its own supplied ID, source lot ID, destination ID, certificate ID and quantity. A retry with the same ID and same inputs must return the existing transfer; reuse with changed inputs must fail. Each affected database row can be locked in one local transaction. All inventory writes will use this workflow. Identify the important defects and propose a corrected model and command flow. No full implementation is required.

```text
transfer(source, destination, kg, transferId):
    if source.issuedKg + kg > source.certifiedKg: reject
    source.issuedKg += kg
    destination.receivedKg += kg
    destination.certificateId = source.certificateId
    transfers[transferId] = Transfer(source.id, destination.id, kg)
```

Answer in at most 360 words.
