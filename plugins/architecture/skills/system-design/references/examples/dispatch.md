# Worked example · Publication without premature visibility

A two-person team distributes new maintenance instructions to depot terminals. Existing relational storage holds approved editions. A terminal may be offline for an hour and needs a full edition on reconnect. A partial edition must never appear current. No per-device delivery service is required unless rollout evidence becomes mandatory.

## Decision

Publish an immutable bundle, verify it, then advance the authoritative edition pointer in one transaction. Keep the pointer and approval audit in the existing application. Terminals stage a download, verify identity and completeness, and atomically activate locally. Keep the prior approved local edition visible with its age only within the agreed safety window. Block use after that window. If immediate revocation is mandatory, offline operation needs a different policy.

```mermaid
flowchart LR
  A["Editor"] -->|approve| P
  subgraph Application
    P["Publisher"] -->|commit active edition| D[("Edition records")]
    Q["Manifest reader"] -->|read| D
  end
  P -->|write immutable bundle| B[("Private object store")]
  T["Depot terminal"] -->|authorized lookup| Q
  T -->|scoped download| B
```

```mermaid
sequenceDiagram
  participant T as Terminal
  participant Q as Manifest reader
  participant D as Edition records
  participant B as Object store
  T->>Q: Request current manifest
  Q->>D: Read approved pointer
  D-->>Q: Edition and digest
  Q-->>T: Authorized manifest and scoped access
  T->>B: Fetch edition
  alt Complete and verified
    B-->>T: Bundle
    T->>T: Activate locally
  else Interrupted
    T->>T: Keep allowed prior edition or block
    T->>Q: Recheck manifest before retry
  end
```

## Check the limit

Assume 600 terminals, a 20 MB compressed bundle and a five-minute reconnect wave. One copy each means 600 × 20 MB / 300 s = 40 MB/s = 320 Mbit/s average across that wave. If half arrive in 30 s, those transfers alone require 300 × 20 MB / 30 s = 200 MB/s to finish within that interval. Neither implies a measured link speed. Account for retries, local branch links and egress price. Stagger checks within the freshness budget before adding edge caches.

Crash after the upload but before pointer commit. Readers must see the old edition, and unreferenced uploads need safe cleanup. Interrupt a terminal during activation and verify restart picks a complete edition. Track oldest active edition and failed refreshes per depot. If policy later requires affirmative receipt, add durable per-terminal acknowledgments with idempotent edition keys and an owner for missing receipts.
