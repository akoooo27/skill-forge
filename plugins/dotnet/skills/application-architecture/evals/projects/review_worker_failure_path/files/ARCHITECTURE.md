# Worker policy

- A queue item may be acknowledged only after the handler reports successful processing.
- Retries are owned by the queue adapter; handlers must let processing failures escape unless they have actually recovered.
- Log useful failure context, but logging alone does not count as recovery.
- Keep the worker independent of the HTTP host and unrelated feature implementations.
