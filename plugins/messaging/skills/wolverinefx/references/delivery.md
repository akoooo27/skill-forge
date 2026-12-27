# Design and test a Wolverine delivery path

Start from the required effect and the existing infrastructure. Map the sender, routing rules, address and binding, transport, acknowledgement, listener mode, handler, persistence and [failure destination](recovery.md) separately. Sending and receiving can use different modes.

## Local or remote

Keep an operation local if one process can own it. A local queue decouples the caller from the handler. Buffered work in memory can vanish on exit. With configured message storage, `opts.Policies.UseDurableLocalQueues()` opts local queues into persistence. Check which other work this affects. Persistence alone does not enroll a business write in the [same transaction](consistency.md). Distinguish a service's local recovery from a shared database queue between services.

For a broker, choose a publisher route and an actual consumer. On RabbitMQ, `opts.UseRabbitMq(new Uri(amqp));` sets up the transport. A direct `opts.PublishMessage<Shipment>().ToRabbitQueue("shipments");` needs a corresponding queue and a consumer such as `opts.ListenToRabbitQueue("shipments");` in the receiver. Verify exchanges, bindings and routing keys when using topics or an existing bus. Provision through the established owner. `AutoProvision()` can create topology and conflicting declarations can break startup. Do not purge or recreate a live queue to resolve an argument mismatch.

**Check RabbitMQ failure retention before rollout.** Even with a durable inbox, a transient native dead-letter copy can disappear on restart or a recovery bridge can drain it without retaining a row. For a new queue requiring database recovery, coordinate `DisableDeadLetterQueueing()` on all relevant declarations, configure real message storage and verify terminal rows by ID after restart. See [recovery](recovery.md).

**Before rejecting an undecodable delivery**, prove the quarantine path. A reject without requeue can lose the only copy. [RabbitMQ dead-letter transfers](https://www.rabbitmq.com/docs/dlx) use no internal publisher confirms by default. Test a missing binding and an unavailable target. If loss is unacceptable, verify [at-least-once dead lettering from a quorum queue](https://www.rabbitmq.com/docs/quorum-queues) or persist the original bytes and metadata in a protected quarantine before acknowledging. If that write fails, keep the delivery unsettled and pause consumption for controlled recovery. Deduplicate by a stable source ID.

## Receiver modes

| Mode | What to inspect |
|---|---|
| Inline | Processing stays with the transport delivery. Verify acknowledgment or rejection, concurrency at the listener and lock or visibility time. |
| Buffered | Early broker acknowledgement and an in-memory backlog can leave no durable copy. Bound the buffer and measure termination loss. |
| Durable inbox | Verify the incoming write before broker release, then handling, retained identity and cleanup. The terminal destination may still be broker-native. |
| NativeAck where supported | Parallel processing with broker acknowledgement pending. Verify endpoint support, prefetch, delivery handles, visibility renewal, duplicate delivery and ordering under redelivery. |

A single worker does not impose global order across nodes, retries and partitions. Name the key and ordering boundary. Test out-of-order and duplicate deliveries. Tune prefetch, bounded buffers, partitions, parallelism and batch sizes against broker quotas, connection pools, transaction duration and downstream capacity. Measure oldest age and committed throughput under a slow dependency. A larger backlog in memory can hide pressure.

## Choose the transport's actual semantics

- [RabbitMQ](https://wolverinefx.net/guide/messaging/transports/rabbitmq/) needs matching vhost, entity arguments, binding, confirms, delivery mode and dead-letter policy. For [Azure Service Bus](https://wolverinefx.net/guide/messaging/transports/azureservicebus/) check lock duration, queues versus subscriptions and session requirements.
- [SQS](https://wolverinefx.net/guide/messaging/transports/sqs/) needs visibility and redrive settings. [SNS](https://wolverinefx.net/guide/messaging/transports/sns/) needs a working subscription and compatible wrapping. [Google Pub/Sub](https://wolverinefx.net/guide/messaging/transports/gcp-pubsub/) needs project, topic, subscription, identity, push or pull mode and acknowledgement deadline.
- [Kafka](https://wolverinefx.net/guide/messaging/transports/kafka) and [Pulsar](https://wolverinefx.net/guide/messaging/transports/pulsar) need explicit partition, group or subscription and offset or cursor recovery decisions. Verify the failure topic and whether later records can advance.
- [NATS](https://wolverinefx.net/guide/messaging/transports/nats) core and JetStream differ in persistence. For [Redis Streams](https://wolverinefx.net/guide/messaging/transports/redis) inspect pending entries, group, trimming and the actual dead-letter stream. In 7.4.3 probes native dead lettering was enabled without an opt-in despite the general tutorial.
- For [MQTT](https://wolverinefx.net/guide/messaging/transports/mqtt) check protocol v5, QoS, sessions and identity across redelivery. The built-in TCP transport lacks security. For [TCP](https://wolverinefx.net/guide/messaging/transports/tcp), [SignalR](https://wolverinefx.net/guide/messaging/transports/signalr), HTTP or gRPC verify disconnect behavior before assuming any broker features.
- For database transports distinguish queue tables and permissions from envelope storage. Check poll delay, contention, shared schema and ownership. For a [custom transport](https://wolverinefx.net/guide/messaging/transports/) verify compliance and declared capabilities.

## Wire contract

Capture a synthetic message from the real producer. Check type alias, content type and serializer, encoding, version, ID, correlation, tenant, timestamps and external header mapping. Test both directions across old and new deployments. For claim checks verify object authorization, expiry beyond retry and replay windows, integrity and cleanup. Encryption and redaction must cover stored payloads, headers, logs and error paths too. Test absent and unreadable bodies.

[Evidence and official guides](sources.md#delivery-and-operations)
