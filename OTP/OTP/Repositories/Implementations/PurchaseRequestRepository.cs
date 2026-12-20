using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OTP.Data;
using OTP.Entities;

namespace OTP.Repositories.Implementations;

internal class PurchaseRequestRepository : IPurchaseRequestRepository
{
    private readonly DataContext _context;

    private readonly ILogger<PurchaseRequestRepository> _logger;

    public PurchaseRequestRepository(DataContext context, ILogger<PurchaseRequestRepository> logger)
    {
        _context = context ??
            throw new ArgumentNullException(nameof(context));
        _logger = logger ??
            throw new ArgumentNullException(nameof(logger));
    }

    public void CreatePurchaseRequest(PurchaseRequest purchaseRequest)
    {
        _logger.LogInformation("Добавление объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(purchaseRequest));
        try
        {
            _context.PurchaseRequests.Add(purchaseRequest);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении объекта");
            throw;
        }
    }

    public IEnumerable<PurchaseRequest> ReadPurchaseRequests(DateTime? dateFrom = null, DateTime? dateTo = null,
        int? materialId = null)
    {
        _logger.LogInformation("Получение всех объектов");
        _logger.LogDebug("Параметры: {dateFrom}, {dateTo}, {materialId}", dateFrom, dateTo, materialId);
        try
        {
            IQueryable<PurchaseRequest> query = _context.PurchaseRequests.AsNoTracking();
            if (dateFrom.HasValue)
            {
                query = query.Where(x => x.RequestDate >= dateFrom.Value);
            }

            if (dateTo.HasValue)
            {
                query = query.Where(x => x.RequestDate <= dateTo.Value);
            }

            if (materialId.HasValue)
            {
                query = query.Where(x => x.MaterialId == materialId.Value);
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
