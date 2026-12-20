using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OTP.Data;
using OTP.Entities;

namespace OTP.Repositories.Implementations;

internal class ProductionIssueRepository : IProductionIssueRepository
{
    private readonly DataContext _context;

    private readonly ILogger<ProductionIssueRepository> _logger;

    public ProductionIssueRepository(DataContext context, ILogger<ProductionIssueRepository> logger)
    {
        _context = context ??
            throw new ArgumentNullException(nameof(context));
        _logger = logger ??
            throw new ArgumentNullException(nameof(logger));
    }

    public void CreateProductionIssue(ProductionIssue productionIssue)
    {
        _logger.LogInformation("Добавление объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(productionIssue));
        using var transaction = _context.Database.BeginTransaction();
        try
        {
            _context.ProductionIssues.Add(productionIssue);
            _context.SaveChanges();
            transaction.Commit();
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            _logger.LogError(ex, "Ошибка при добавлении объекта");
            throw;
        }
    }

    public void DeleteProductionIssue(int id)
    {
        _logger.LogInformation("Удаление объекта");
        _logger.LogDebug("Объект: {id}", id);
        using var transaction = _context.Database.BeginTransaction();
        try
        {
            var entity = _context.ProductionIssues.Include(x => x.Materials).FirstOrDefault(x => x.Id == id) ??
                throw new InvalidOperationException($"Запись с идентификатором {id} не найдена");
            _context.ProductionIssues.Remove(entity);
            _context.SaveChanges();
            transaction.Commit();
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            _logger.LogError(ex, "Ошибка при удалении объекта");
            throw;
        }
    }

    public IEnumerable<ProductionIssue> ReadProductionIssues(DateTime? dateFrom = null, DateTime? dateTo = null,
        int? productId = null, int? warehouseId = null, int? materialId = null)
    {
        _logger.LogInformation("Получение всех объектов");
        _logger.LogDebug("Параметры: {dateFrom}, {dateTo}, {productId}, {warehouseId}, {materialId}",
            dateFrom, dateTo, productId, warehouseId, materialId);
        try
        {
            IQueryable<ProductionIssue> query = _context.ProductionIssues
                .AsNoTracking()
                .Include(x => x.Materials);
            if (dateFrom.HasValue)
            {
                query = query.Where(x => x.IssueDate >= dateFrom.Value);
            }

            if (dateTo.HasValue)
            {
                query = query.Where(x => x.IssueDate <= dateTo.Value);
            }

            if (productId.HasValue)
            {
                query = query.Where(x => x.ProductId == productId.Value);
            }

            if (warehouseId.HasValue)
            {
                query = query.Where(x => x.WarehouseId == warehouseId.Value);
            }

            if (materialId.HasValue)
            {
                query = query.Where(x => x.Materials.Any(m => m.MaterialId == materialId.Value));
            }

            return query.OrderBy(x => x.Id).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении всех объектов");
            throw;
        }
    }
}
