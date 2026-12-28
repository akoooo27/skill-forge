public async Task Forward(Uri uri, Stream destination, CancellationToken token)
{
    using var response = await client.GetAsync(uri, token);
    response.EnsureSuccessStatusCode();
    await response.Content.CopyToAsync(destination, token);
}
