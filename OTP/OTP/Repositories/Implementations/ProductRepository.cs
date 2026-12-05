using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OTP.Data;
using OTP.Entities;

namespace OTP.Repositories.Implementations;

internal class ProductRepository : IProductRepository
{
    private readonly DataContext _context;

    private readonly ILogger<ProductRepository> _logger;

    public ProductRepository(DataContext context, ILogger<ProductRepository> logger)
    {
        _context = context ??
            throw new ArgumentNullException(nameof(context));
        _logger = logger ??
            throw new ArgumentNullException(nameof(logger));
    }

    public void CreateProduct(Product product)
    {
        _logger.LogInformation("Добавление объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(product));
        try
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении объекта");
            throw;
        }
    }

    public void DeleteProduct(int id)
    {
        _logger.LogInformation("Удаление объекта");
        _logger.LogDebug("Объект: {id}", id);
        try
        {
            var entity = _context.Products.FirstOrDefault(x => x.Id == id) ??
                throw new InvalidOperationException($"Запись с идентификатором {id} не найдена");
            _context.Products.Remove(entity);
            _context.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при удалении объекта");
            throw new InvalidOperationException("Запись используется в других данных и не может быть удалена", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении объекта");
            throw;
        }
    }

    public Product ReadProductById(int id)
    {
        _logger.LogInformation("Получение объекта по идентификатору");
        _logger.LogDebug("Объект: {id}", id);
        try
        {
            return _context.Products.AsNoTracking().FirstOrDefault(x => x.Id == id) ??
                throw new InvalidOperationException($"Запись с идентификатором {id} не найдена");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении объекта по идентификатору");
            throw;
        }
    }

    public IEnumerable<Product> ReadProducts()
    {
        _logger.LogInformation("Получение всех объектов");
        try
        {
            return _context.Products.AsNoTracking().OrderBy(x => x.Id).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении всех объектов");
            throw;
        }
    }

    public void UpdateProduct(Product product)
    {
        _logger.LogInformation("Редактирование объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(product));
        try
        {
            var existing = _context.Products.FirstOrDefault(x => x.Id == product.Id) ??
                throw new InvalidOperationException($"Запись с идентификатором {product.Id} не найдена");
            _context.Entry(existing).CurrentValues.SetValues(product);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при редактировании объекта");
            throw;
        }
    }
}
