public sealed class BlobStore(HttpClient http) : IBlobStore
{
    public async Task Put(string key, byte[] bytes, CancellationToken ct)
    {
        using var content = new ByteArrayContent(bytes);
        using var response = await http.PutAsync("objects/" + key, content, ct);
        response.EnsureSuccessStatusCode();
    }
}
