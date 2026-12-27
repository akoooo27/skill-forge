Review this media import flow against the policy. Provide offline architectural advice only, with concrete risks and practical next steps. Do not edit files and do not ask follow-up questions. Explain which component should own each responsibility and trace the failure behavior.

Local policy
- The application layer coordinates use cases and depends only on domain abstractions.
- Domain rules must be enforced even when an alternate adapter invokes them.
- Infrastructure owns persistence and external storage details.
- A successful import response means both metadata and the blob can be retrieved; partial success must be recoverable.
- Cancellation and caller-visible errors must remain intentional rather than being silently swallowed.
