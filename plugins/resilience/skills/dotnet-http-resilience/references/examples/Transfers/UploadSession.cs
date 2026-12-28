using System.Net;

// Fictional provider contract. Session is bound to this source, principal and length.
// A single writer may query the durable byte offset and append only at that exact offset.
static class UploadSession
{
    public static async Task Exercise(byte[] source, bool conflictingOffset)
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(3));
        using var remote = new SessionHandler(conflictingOffset);
        using var client = new HttpClient(remote, disposeHandler: false);
        const string session = "https://local.invalid/sessions/one";
        async Task<HttpStatusCode> Append(int start)
        {
            using var request = new HttpRequestMessage(HttpMethod.Patch, session)
            {
                Content = new ByteArrayContent(source, start, source.Length - start)
            };
            request.Headers.Add("Upload-Offset", start.ToString(System.Globalization.CultureInfo.InvariantCulture));
            using var response = await client.SendAsync(request, deadline.Token);
            return response.StatusCode;
        }

        try
        {
            await Append(0);
            throw new InvalidOperationException("Interruption was not injected");
        }
        catch (HttpRequestException ex) when (ex.HttpRequestError == HttpRequestError.ConnectionError)
        {
            using var query = new HttpRequestMessage(HttpMethod.Head, session);
            using var status = await client.SendAsync(query, deadline.Token);
            status.EnsureSuccessStatusCode();
            var value = status.Headers.GetValues("Upload-Offset").Single();
            if (!int.TryParse(value, System.Globalization.NumberStyles.None,
                    System.Globalization.CultureInfo.InvariantCulture, out var offset) ||
                offset <= 0 || offset >= source.Length)
                throw new InvalidDataException("Stop and reconcile session state");
            var result = await Append(offset);
            if (result != (conflictingOffset ? HttpStatusCode.Conflict : HttpStatusCode.NoContent))
                throw new InvalidOperationException("Unexpected append outcome");
        }
        int expected = conflictingOffset ? source.Length / 2 : source.Length;
        if (remote.Patches != 2 || remote.Queries != 1 ||
            !remote.Stored.SequenceEqual(source.Take(expected)))
            throw new InvalidOperationException("Session duplicated, lost or reordered bytes");
        Console.WriteLine($"upload-session conflict={conflictingOffset} queries=1 patches=2 stored={expected}");
    }

    private sealed class SessionHandler(bool conflict) : HttpMessageHandler
    {
        public readonly List<byte> Stored = [];
        public int Patches, Queries;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            if (request.Method == HttpMethod.Head)
            {
                Queries++;
                var status = new HttpResponseMessage(HttpStatusCode.OK);
                status.Headers.Add("Upload-Offset", Stored.Count.ToString(System.Globalization.CultureInfo.InvariantCulture));
                return status;
            }
            if (request.Method != HttpMethod.Patch) throw new InvalidOperationException();
            Patches++;
            if (request.Headers.GetValues("Upload-Offset").Single() != Stored.Count.ToString(System.Globalization.CultureInfo.InvariantCulture))
                throw new InvalidOperationException("Incorrect offset");
            if (Patches == 2 && conflict) return new(HttpStatusCode.Conflict);
            await using var body = await request.Content!.ReadAsStreamAsync(ct);
            var bytes = new byte[Patches == 1 ? body.Length / 2 : body.Length];
            await body.ReadExactlyAsync(bytes, ct);
            Stored.AddRange(bytes);
            if (Patches == 1)
                throw new HttpRequestException(HttpRequestError.ConnectionError, "Disconnect after partial upload");
            return new(HttpStatusCode.NoContent);
        }
    }
}
