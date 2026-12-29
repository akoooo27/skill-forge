// Invoked on the dispatcher. ReadAsync is a Task API.
private void Click(object sender, RoutedEventArgs e) =>
    Caption.Text = LoadAsync().GetAwaiter().GetResult();

private async Task<string> LoadAsync()
{
    if (cache.TryGetValue(Key, out string value)) return value;
    var bytes = await client.ReadAsync(Key);
    return DecodeAndIndex(bytes); // synchronous, input size varies
}
