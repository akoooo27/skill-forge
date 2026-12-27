public sealed class MediaRecord(Guid id, string name, long length, DateTimeOffset createdAt)
{
    public Guid Id { get; } = id;
    public string Name { get; } = name;
    public long Length { get; } = length;
    public DateTimeOffset CreatedAt { get; } = createdAt;
}
