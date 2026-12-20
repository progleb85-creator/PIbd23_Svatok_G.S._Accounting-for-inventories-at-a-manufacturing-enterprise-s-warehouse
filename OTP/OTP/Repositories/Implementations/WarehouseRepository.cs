using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OTP.Data;
using OTP.Entities;

namespace OTP.Repositories.Implementations;

internal class WarehouseRepository : IWarehouseRepository
{
    private readonly DataContext _context;

    private readonly ILogger<WarehouseRepository> _logger;

    public WarehouseRepository(DataContext context, ILogger<WarehouseRepository> logger)
    {
        _context = context ??
            throw new ArgumentNullException(nameof(context));
        _logger = logger ??
            throw new ArgumentNullException(nameof(logger));
    }

    public void CreateWarehouse(Warehouse warehouse)
    {
        _logger.LogInformation("Добавление объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(warehouse));
        try
        {
            _context.Warehouses.Add(warehouse);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении объекта");
            throw;
        }
    }

    public void DeleteWarehouse(int id)
    {
        _logger.LogInformation("Удаление объекта");
        _logger.LogDebug("Объект: {id}", id);
        try
        {
            var entity = _context.Warehouses.FirstOrDefault(x => x.Id == id) ??
                throw new InvalidOperationException($"Запись с идентификатором {id} не найдена");
            _context.Warehouses.Remove(entity);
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

    public Warehouse ReadWarehouseById(int id)
    {
        _logger.LogInformation("Получение объекта по идентификатору");
        _logger.LogDebug("Объект: {id}", id);
        try
        {
            return _context.Warehouses.AsNoTracking().FirstOrDefault(x => x.Id == id) ??
                throw new InvalidOperationException($"Запись с идентификатором {id} не найдена");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении объекта по идентификатору");
            throw;
        }
    }

    public IEnumerable<Warehouse> ReadWarehouses()
    {
        _logger.LogInformation("Получение всех объектов");
        try
        {
            return _context.Warehouses.AsNoTracking().OrderBy(x => x.Id).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении всех объектов");
            throw;
        }
    }

    public void UpdateWarehouse(Warehouse warehouse)
    {
        _logger.LogInformation("Редактирование объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(warehouse));
        try
        {
            var existing = _context.Warehouses.FirstOrDefault(x => x.Id == warehouse.Id) ??
                throw new InvalidOperationException($"Запись с идентификатором {warehouse.Id} не найдена");
            _context.Entry(existing).CurrentValues.SetValues(warehouse);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при редактировании объекта");
            throw;
        }
    }
}
