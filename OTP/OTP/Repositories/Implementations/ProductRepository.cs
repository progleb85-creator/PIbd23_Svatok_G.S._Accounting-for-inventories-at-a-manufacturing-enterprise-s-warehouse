using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OTP.Repositories.Implementations;

namespace OTP.Repositories.Implementations;

public sealed class ProductRepository : EfCrudRepository<Product>, IProductRepository
{
    public ProductRepository(DataContext context, ILogger<ProductRepository> logger)
        : base(context, logger)
    {
    }

    protected override bool UsesTransaction => true;

    protected override IQueryable<Product> Query => base.Query.Include(product => product.Norms);

    public bool ArticleExists(string article, int excludeId)
    {
        var normalized = article.Trim().ToLower();
        return Context.Products.Any(p => p.Id != excludeId && p.Article.ToLower() == normalized);
    }

    public override void Update(Product item)
    {
        Guard.NotNull(item, nameof(item));
        Logger.LogInformation("Product: обновление {@Item}", item);

        Execute("обновление", () =>
        {
            Context.ProductMaterials.Where(link => link.ProductId == item.Id).ExecuteDelete();

            var stored = Context.Products.First(product => product.Id == item.Id);
            stored.Update(
                item.Name,
                item.Article,
                item.Norms.Select(link => ProductMaterial.Create(link.MaterialId, link.QuantityPerUnit)));
            Context.SaveChanges();
        });

        Logger.LogInformation("Product: обновлено, Id = {Id}", item.Id);
    }
}
