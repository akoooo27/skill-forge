public Task Import(IEnumerable<Uri> urls, CancellationToken stop) =>
    Task.WhenAll(urls.Select(async url =>
    {
        using var stream = client.GetStreamAsync(url).Result;
        await StoreAsync(url, stream, stop);
    }));
