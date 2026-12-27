using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog;

public sealed record FranchiseScope(int FranchiseId);
public sealed class Product
{
    public int Id { get; set; }
    public int FranchiseId { get; set; }
    public string Name { get; set; } = "";
    public bool Archived { get; set; }
}

public sealed class CatalogDb(
    DbContextOptions<CatalogDb> options, FranchiseScope scope) : DbContext(options)
{
    private readonly int _franchiseId = scope.FranchiseId;
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().ToTable("Product");
        modelBuilder.Entity<Product>()
            .HasQueryFilter(p => p.FranchiseId == _franchiseId && !p.Archived);
    }
}

public static class CatalogServices
{
    public static void Register(IServiceCollection services, string connectionString,
        Func<IServiceProvider, FranchiseScope> resolveScope)
    {
        services.AddScoped<FranchiseScope>(resolveScope);
        services.AddDbContext<CatalogDb>(options => options.UseNpgsql(connectionString));
        services.AddScoped<ProductSearch>();
    }
}

public sealed class ProductSearch(CatalogDb db)
{
    public Task<string[]> Search(string prefix, CancellationToken cancellationToken) =>
        db.Products.AsNoTracking().Where(p => p.Name.StartsWith(prefix))
            .OrderBy(p => p.Name).ThenBy(p => p.Id).Select(p => p.Name)
            .Take(25).ToArrayAsync(cancellationToken);
}
