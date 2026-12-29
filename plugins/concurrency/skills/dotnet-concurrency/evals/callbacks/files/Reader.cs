async Task<int> Read(CancellationToken token)
{
    using var lease = await pool.RentAsync(token);
    var device = lease.Device;
    var promise = new TaskCompletionSource<int>();
    device.Done += value => promise.TrySetResult(value);
    device.Start();
    using var registration = token.Register(() => promise.TrySetCanceled(token));
    return await promise.Task;
}
