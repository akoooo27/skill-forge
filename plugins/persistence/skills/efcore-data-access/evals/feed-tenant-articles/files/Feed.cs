using Microsoft.EntityFrameworkCore;

public static class Feed
{
    public static async Task<IReadOnlyList<FeedRow>> ReadAsync(
        NewsDb db, string tenant, int offset, int limit, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfLessThan(limit, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(limit, 20);

        var articles = await db.Articles.AsNoTracking()
            .Where(article => article.Tenant == tenant && article.Published)
            .OrderByDescending(article => article.PublicationOrder)
            .ThenByDescending(article => article.Id)
            .Skip(offset)
            .Take(limit)
            .ToListAsync(cancellationToken);

        var result = new List<FeedRow>();
        foreach (var article in articles)
        {
            var author = await db.Authors.Where(author => author.Id == article.AuthorId)
                .Select(author => author.Name)
                .FirstOrDefaultAsync(cancellationToken);
            var visible = await db.Comments.CountAsync(
                comment => comment.ArticleId == article.Id && comment.Visible, cancellationToken);
            result.Add(new FeedRow(article.Id, article.Title, author, visible));
        }

        return result;
    }
}
