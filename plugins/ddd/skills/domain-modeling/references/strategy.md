# Draw a map that changes a decision

**Subdomains** describe business capabilities. Group related use cases, then ask what winning looks like for this organization [K1]. A core capability differentiates it. Invest where learning changes its advantage. A generic capability has substantially the same solution available to competitors. Consider buying or adapting. Supporting work is specific but provides no direct differentiation. Keep it economical. Complexity and strategic importance are separate questions. Verify both before inferring the implementation from the label.

**Bounded contexts** specify where a model and its language apply [K5]. For each decision record who can change its rule, authoritative facts and writes. A single team can own several contexts. A subdomain can participate in several models and a coherent model can cover multiple capabilities. A module organizes code. A deployment unit ships together. A microservice adds an independently operated interface. A vocabulary difference justifies investigating a model boundary even inside one process [K6].

## Map one interaction

Write “upstream supplier → downstream consumer, fact or service, translation, owner of exceptions.” Direction follows dependency on the supplied meaning, even when the consumer initiates a request. Trace one ID across that arrow. If a parent is approved, can a child move independently or belong to several parents? Verify the association and its version. Map reverse dependencies separately. Mark present versus proposed arrangements. [K7]

An arrow can carry information without granting permission or imposing a prerequisite. If the recipient needs the fact to authorize action, verify that requirement with its decision owner. Otherwise show the integration as informational or provisional.

A printer's **edition** identifies printable content. Distribution's **edition** is a sellable regional bundle of formats. Editorial → Distribution supplies a publication revision. Distribution links each bundle ID to its member revision IDs, allows a revision in several bundles and quarantines unknown ones. Editorial can withdraw a revision. Only Distribution can decide whether the incomplete bundle is sellable. Specify when that withdrawal must block a sale before choosing asynchronous propagation.

- Conform to an acceptable stable upstream model. If its assumptions would corrupt local decisions, put an anti-corruption layer at the consumer. Translate identifiers, units, status, missing information and changes in meaning. Test an unsupported value. A renaming wrapper alone buys little.
- A supplier serving many consumers can publish a stable contract (open-host service). Closely collaborating teams may coordinate as partners or share a deliberately tiny kernel with joint change control. Duplicate cheap incidental work when integration costs more than independent solutions.

Start broad where knowledge is weak and the team can keep language coherent [K8]. Try internal modules first. Repeated simultaneous changes, circular checks and transactions across every proposed boundary favor consolidation. Conflicting lifecycle rules, separate decision owners and a stable translation favor a split. Trace an actual change through both arrangements. Move one decision with its writers, then reassess operational cost and coupling.
