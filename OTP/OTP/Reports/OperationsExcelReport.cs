using Microsoft.Extensions.Logging;
using OTP.Repositories;
using OTP.Reports.Builders;
using OTP.Models.Enums;

namespace OTP.Reports;

public sealed class OperationsExcelReport
{
    private static readonly string[] Headers =
    {
        "Дата", "Материал", "Операция", "Склад",
        "Поступило", "Передано в производство", "Возвращено (брак)", "Заказано по заявкам"
    };

    private readonly IMaterialRepository _materials;
    private readonly IWarehouseRepository _warehouses;
    private readonly IStockMovementRepository _movements;
    private readonly IPurchaseRequestRepository _requests;
    private readonly ILogger<OperationsExcelReport> _logger;

    public OperationsExcelReport(
        IMaterialRepository materials,
        IWarehouseRepository warehouses,
        IStockMovementRepository movements,
        IPurchaseRequestRepository requests,
        ILogger<OperationsExcelReport> logger)
    {
        _materials = materials;
        _warehouses = warehouses;
        _movements = movements;
        _requests = requests;
        _logger = logger;
    }

    public void Generate(string path, DateTime from, DateTime to, int? materialId)
    {
        if (from.Date > to.Date)
        {
            throw new ArgumentException("Дата начала периода позже даты окончания.");
        }

        _logger.LogInformation(
            "Отчет «Операции по материалам» (Excel): файл {Path}, период {From:d} — {To:d}, материал {MaterialId}",
            path, from, to, materialId);

        try
        {
            var materialNames = _materials.GetAll().ToDictionary(m => m.Id, m => m.Name);
            var rows = LoadRows(from.Date, to.Date, materialId, materialNames);//

            if (rows.Count == 0)
            {
                throw new ArgumentException("За выбранный период операций не найдено.");
            }

            var materialsCount = rows.GroupBy(row => row.Material).Count();
            var materialTitle = materialId is { } id ? materialNames.GetValueOrDefault(id, "?") : "все материалы";

            using var builder = new ExcelBuilder(path);
            builder
                .AddTitle("Операции по материалам")
                .AddText($"Период: {from:dd.MM.yyyy} — {to:dd.MM.yyyy}. Материал: {materialTitle}")
                .AddText($"Материалов в отчете: {materialsCount}")
                .AddTable(Headers, rows.Select(ToCells).ToList())
                .AddTotalRow(new object?[]
                {
                    "Итого",
                    $"операций: {rows.Count}",
                    string.Empty,
                    string.Empty,
                    rows.Sum(row => row.Received),
                    rows.Sum(row => row.Issued),
                    rows.Sum(row => row.Defect),
                    rows.Sum(row => row.Requested)
                })
                .Build();

            _logger.LogInformation("Отчет «Операции по материалам» (Excel) сформирован: {Path}, строк {Count}", path, rows.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка формирования отчета «Операции по материалам» (Excel): {Path}", path);
            throw;
        }
    }

    private static IReadOnlyList<object?> ToCells(OperationRow row) => new object?[]
    {
        row.Date.ToString("dd.MM.yyyy"),
        row.Material,
        row.Operation,
        row.Warehouse,
        NonZero(row.Received),
        NonZero(row.Issued),
        NonZero(row.Defect),
        NonZero(row.Requested)
    };

    private static object? NonZero(decimal value) => value == 0 ? null : value;

    private List<OperationRow> LoadRows(DateTime from, DateTime to, int? materialId, Dictionary<int, string> materialNames)
    {
        var warehouseNames = _warehouses.GetAll().ToDictionary(w => w.Id, w => w.Name);

        var movementRows = _movements.GetAll()
            .Where(movement => movement.Date >= from && movement.Date <= to)//
            .SelectMany(movement => movement.Items
                .Where(item => materialId is null || item.MaterialId == materialId)
                .Select(item => new OperationRow(
                    movement.Date,
                    materialNames.GetValueOrDefault(item.MaterialId, "?"),
                    EnumNames.Get(movement.Type),
                    warehouseNames.GetValueOrDefault(movement.WarehouseId, "?"),
                    movement.Type == MovementType.Receipt ? item.Quantity : 0,
                    movement.Type == MovementType.IssueToProduction ? item.Quantity : 0,
                    movement.Type == MovementType.DefectReturn ? item.Quantity : 0,
                    0)));

        var requestRows = _requests.GetAll()
            .Where(request => request.Date >= from && request.Date <= to)
            .Where(request => materialId is null || request.MaterialId == materialId)
            .Select(request => new OperationRow(
                request.Date,
                materialNames.GetValueOrDefault(request.MaterialId, "?"),
                "Заявка на закупку",
                "—",
                0,
                0,
                0,
                request.Quantity));

        return movementRows
            .Concat(requestRows)
            .OrderBy(row => row.Date)
            .ThenBy(row => row.Material)
            .ToList();
    }

    private sealed record OperationRow(
        DateTime Date,
        string Material,
        string Operation,
        string Warehouse,
        decimal Received,
        decimal Issued,
        decimal Defect,
        decimal Requested);
}
