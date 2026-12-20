using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OTP.Data;
using OTP.Entities;
using OTP.Entities.Enums;

namespace OTP.Repositories.Implementations;

internal class MaterialRepository : IMaterialRepository
{
    private readonly DataContext _context;

    private readonly ILogger<MaterialRepository> _logger;

    public MaterialRepository(DataContext context, ILogger<MaterialRepository> logger)
    {
        _context = context ??
            throw new ArgumentNullException(nameof(context));
        _logger = logger ??
            throw new ArgumentNullException(nameof(logger));
    }

    public void CreateMaterial(Material material)
    {
        _logger.LogInformation("Добавление объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(material));
        try
        {
            _context.Materials.Add(material);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении объекта");
            throw;
        }
    }

    public void DeleteMaterial(int id)
    {
        _logger.LogInformation("Удаление объекта");
        _logger.LogDebug("Объект: {id}", id);
        try
        {
            var entity = _context.Materials.FirstOrDefault(x => x.Id == id) ??
                throw new InvalidOperationException($"Запись с идентификатором {id} не найдена");
            _context.Materials.Remove(entity);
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

    public Material ReadMaterialById(int id)
    {
        _logger.LogInformation("Получение объекта по идентификатору");
        _logger.LogDebug("Объект: {id}", id);
        try
        {
            return _context.Materials.AsNoTracking().FirstOrDefault(x => x.Id == id) ??
                throw new InvalidOperationException($"Запись с идентификатором {id} не найдена");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении объекта по идентификатору");
            throw;
        }
    }

    public IEnumerable<Material> ReadMaterials()
    {
        _logger.LogInformation("Получение всех объектов");
        try
        {
            return _context.Materials.AsNoTracking().OrderBy(x => x.Id).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении всех объектов");
            throw;
        }
    }

    public void UpdateMaterial(Material material)
    {
        _logger.LogInformation("Редактирование объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(material));
        try
        {
            var existing = _context.Materials.FirstOrDefault(x => x.Id == material.Id) ??
                throw new InvalidOperationException($"Запись с идентификатором {material.Id} не найдена");
            _context.Entry(existing).CurrentValues.SetValues(material);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при редактировании объекта");
            throw;
        }
    }
}
