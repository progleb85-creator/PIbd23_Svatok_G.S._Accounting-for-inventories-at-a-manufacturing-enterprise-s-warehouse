using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OTP.Data;
using OTP.Entities;

namespace OTP.Repositories.Implementations;

internal class DefectReturnRepository : IDefectReturnRepository
{
    private readonly DataContext _context;

    private readonly ILogger<DefectReturnRepository> _logger;

    public DefectReturnRepository(DataContext context, ILogger<DefectReturnRepository> logger)
    {
        _context = context ??
            throw new ArgumentNullException(nameof(context));
        _logger = logger ??
            throw new ArgumentNullException(nameof(logger));
    }

    public void CreateDefectReturn(DefectReturn defectReturn)
    {
        _logger.LogInformation("Добавление объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(defectReturn));
        try
        {
            _context.DefectReturns.Add(defectReturn);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении объекта");
            throw;
        }
    }

    public IEnumerable<DefectReturn> ReadDefectReturns(DateTime? dateFrom = null, DateTime? dateTo = null,
        int? materialId = null, int? warehouseId = null)
    {
        _logger.LogInformation("Получение всех объектов");
        _logger.LogDebug("Параметры: {dateFrom}, {dateTo}, {materialId}, {warehouseId}",
            dateFrom, dateTo, materialId, warehouseId);
        try
        {
            IQueryable<DefectReturn> query = _context.DefectReturns.AsNoTracking();
            if (dateFrom.HasValue)
            {
                query = query.Where(x => x.ReturnDate >= dateFrom.Value);
            }

            if (dateTo.HasValue)
            {
                query = query.Where(x => x.ReturnDate <= dateTo.Value);
            }

            if (materialId.HasValue)
            {
                query = query.Where(x => x.MaterialId == materialId.Value);
            }

            if (warehouseId.HasValue)
            {
                query = query.Where(x => x.WarehouseId == warehouseId.Value);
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
