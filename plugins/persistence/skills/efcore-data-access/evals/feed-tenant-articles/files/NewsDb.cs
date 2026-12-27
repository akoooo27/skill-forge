using Microsoft.EntityFrameworkCore;

public sealed class NewsDb(DbContextOptions<NewsDb> options) : DbContext(options)
{
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Comment> Comments => Set<Comment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Article>().HasKey(article => new { article.Tenant, article.Id });
        modelBuilder.Entity<Author>().HasKey(author => new { author.Tenant, author.Id });
        modelBuilder.Entity<Comment>().HasKey(comment => new { comment.Tenant, comment.Id });
    }
}

public sealed record FeedRow(int Id, string Title, string? AuthorName, int VisibleComments);

public sealed class Article
{
    public string Tenant { get; set; } = "";
    public int Id { get; set; }
    public int AuthorId { get; set; }
    public string Title { get; set; } = "";
    public bool Published { get; set; }
    public int PublicationOrder { get; set; }
}

public sealed class Author
{
    public string Tenant { get; set; } = "";
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public sealed class Comment
{
    public string Tenant { get; set; } = "";
    public int Id { get; set; }
    public int ArticleId { get; set; }
    public bool Visible { get; set; }
}
