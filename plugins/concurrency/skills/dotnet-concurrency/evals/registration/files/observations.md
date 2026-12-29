Two aggregate stack samples 15 seconds apart during a burst of disconnects.
Both samples include these call paths (caller first).
  Request.Complete -> Decision.Finish -> CancellationTokenRegistration.Dispose -> WaitForCallbackToComplete
  Connection.Abort -> CancellationTokenSource.Cancel -> Decision constructor lambda -> Monitor.Enter
Samples do not include object addresses, registration IDs or request IDs. There were hundreds of decisions live.
CPU averaged 21%. Work queue length grew alongside the worker count. No data about the downstream write.
