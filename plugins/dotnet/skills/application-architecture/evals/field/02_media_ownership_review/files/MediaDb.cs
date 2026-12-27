public sealed class MediaDb(DbContextOptions<MediaDb> options) : DbContext(options)
{
    public DbSet<MediaRecord> Media => Set<MediaRecord>();
}
