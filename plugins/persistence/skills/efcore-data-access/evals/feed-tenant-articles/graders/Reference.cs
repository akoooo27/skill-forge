using Microsoft.EntityFrameworkCore;

public static class Feed
{
    public static async Task<IReadOnlyList<FeedRow>> ReadAsync(
        NewsDb db, string tenant, int offset, int limit, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfLessThan(limit, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(limit, 20);

        return await db.Articles
            .Where(article => article.Tenant == tenant && article.Published)
            .OrderByDescending(article => article.PublicationOrder)
            .ThenByDescending(article => article.Id)
            .Skip(offset)
            .Take(limit)
            .Select(article => new FeedRow(
                article.Id,
                article.Title,
                db.Authors.Where(author => author.Tenant == article.Tenant && author.Id == article.AuthorId)
                    .Select(author => author.Name)
                    .FirstOrDefault(),
                db.Comments.Count(comment =>
                    comment.Tenant == article.Tenant && comment.ArticleId == article.Id && comment.Visible)))
            .ToListAsync(cancellationToken);
    }
}
