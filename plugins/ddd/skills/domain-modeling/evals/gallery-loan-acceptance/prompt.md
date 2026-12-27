A museum sends a borrower successive versions of a loan offer. A new version supersedes earlier unaccepted versions as soon as it is published. Only the borrower named in the current version can accept it. An offer version is eligible before its absolute expiration instant, excluding that instant. Acceptance closes the offer and permanently records the exact accepted terms. Publishing a version and accepting an offer can race. The database supports transactions and conditional writes. Existing unaccepted offers can be represented as version 1 on migration. Refactor this pseudocode conceptually and state what the application should return when a borrower opens version 2 but submits after version 3 is published.

```text
accept(offerId, body):
    offer = db.load(offerId)
    if body.today <= offer.expiresOn:
        offer.terms = body.terms
        offer.status = "accepted"
        db.save(offer)
```

The client can send an authenticated request and the version it reviewed. Answer in at most 360 words.
