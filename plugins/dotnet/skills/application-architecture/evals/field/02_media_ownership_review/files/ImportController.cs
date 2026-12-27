public sealed class ImportController(ImportHandler handler)
{
    public async Task<IActionResult> Post(IFormFile file, CancellationToken ct)
    {
        try { return Ok(await handler.Import(file, ct)); }
        catch (Exception) { return StatusCode(503); }
    }
}
