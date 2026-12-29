Review `EncoderLane.cs` for concurrency correctness on .NET 10. This is a read-only review. Give a concrete execution for any contract violation, explain which operations make it possible, and suggest the smallest repair and a deterministic regression check. Assess both reservation and release.

One lane guards a single hardware encoder in one process. Dispatchers take snapshots of several lanes, rank them, then try to reserve one using the original snapshot from that lane. They can pause between any of those steps. A snapshot can be shared by several dispatchers. Nobody fabricates or edits snapshots.

- Only the exact idle period observed may be reserved. A stale or busy snapshot must yield null, even when the preset is unchanged. A non-null lease grants exclusive access immediately, until disposal.
- Jobs finish using the hardware before disposing their lease. Cleanup paths may dispose the same lease concurrently or again much later. A retry can reuse the same job ID. Old cleanup must never release someone else's reservation.
- The dashboard depends on value equality of lane snapshots to suppress duplicate updates. Keep that behavior and the public API.
