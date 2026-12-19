using Microsoft.Extensions.Logging;
using OTP.Repositories;
using OTP.Reports.Builders;
using OTP.Models.Enums;

namespace OTP.Reports;

public sealed class StockPiePdfReport
{
    private readonly IMaterialRepository _materials;
    private readonly IStockMovementRepository _movements;
    private readonly ILogger<StockPiePdfReport> _logger;

    public StockPiePdfReport(
        IMaterialRepository materials,
        IStockMovementRepository movements,
        ILogger<StockPiePdfReport> logger)
    {
        _materials = materials;
        _movements = movements;
        _logger = logger;
    }

    public void Generate(string path, DateTime date, MovementType type)
    {
        _logger.LogInformation(
            "Отчет «Диаграмма движения материалов» (PDF): файл {Path}, дата {Date:d}, тип операции {Type}",
            path, date, type);

        try
        {
            var materialNames = _materials.GetAll().ToDictionary(m => m.Id, m => m.Name);

            var data = _movements.GetAll()
                .Where(movement => movement.Date.Date == date.Date && movement.Type == type)
                .SelectMany(movement => movement.Items)
                .GroupBy(item => item.MaterialId)
                .Select(group => (
                    Label: materialNames.GetValueOrDefault(group.Key, "?"),
                    Value: (double)group.Sum(item => item.Quantity)))
                .OrderByDescending(item => item.Value)
                .ToList();

            if (data.Count == 0)
            {
                throw new ArgumentException("На выбранную дату операций такого типа не найдено.");
            }

            new PdfBuilder()
                .AddHeading($"Распределение материалов: {EnumNames.Get(type).ToLower()}")
                .AddText($"Дата: {date:dd.MM.yyyy}")
                .AddText("Доля каждого материала в общем количестве по операциям за день.")
                .AddPieChart((IReadOnlyList<(string Label, double Value)>)data)
                .Save(path);

            _logger.LogInformation("Отчет «Диаграмма движения материалов» (PDF) сформирован: {Path}, материалов {Count}", path, data.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка формирования отчета «Диаграмма движения материалов» (PDF): {Path}", path);
            throw;
        }
    }
}
