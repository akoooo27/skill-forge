# Case: Shared worker cancellation and retries

A .NET hosted worker reads jobs from one queue shared by six replicas. The delivery contract is **at least once**: a job may be delivered again after a crash or visibility timeout. A job calls a partner API to create a shipment, then records the returned tracking number in the local database. The partner accepts an idempotency key and returns the original result for repeated requests with the same key. The queue lease expires after 45 seconds. The product requires a job to be retried after transient failure, but stopped hosts must stop taking new jobs promptly and must not acknowledge unfinished work as successful.

Current simplified loop:

```csharp
while (true)
{
    var job = await queue.ReceiveAsync(CancellationToken.None);
    try { await partner.CreateShipmentAsync(job.OrderId); }
    catch (Exception) { await Task.Delay(1000); }
    await queue.AckAsync(job.Id);
}
```

In no more than 400 words, propose the worker’s cancellation, retry, acknowledgment, and duplicate-effect behavior. State how the idempotency key is chosen, what happens when cancellation arrives during a partner call, and how retry timing should relate to the lease. Keep the answer within the stated delivery contract.
