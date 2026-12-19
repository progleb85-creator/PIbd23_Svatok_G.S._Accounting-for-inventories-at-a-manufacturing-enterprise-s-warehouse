namespace OTP.Repositories;

public interface IProductRepository : ICrudRepository<Product>
{
    bool ArticleExists(string article, int excludeId);
}
