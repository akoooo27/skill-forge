public sealed class ImportHandler(MediaDb db, IBlobStore blobs, IClock clock)
{
    public async Task<Guid> Import(IFormFile file, CancellationToken ct)
    {
        var id = Guid.NewGuid();
        var bytes = new byte[file.Length];
        await file.OpenReadStream().ReadExactlyAsync(bytes, ct);
        await blobs.Put(id.ToString(), bytes, ct);
        db.Media.Add(new MediaRecord(id, file.FileName, file.Length, clock.UtcNow));
        await db.SaveChangesAsync(ct);
        return id;
    }
}
