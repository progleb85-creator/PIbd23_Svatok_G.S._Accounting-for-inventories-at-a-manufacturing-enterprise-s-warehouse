using Microsoft.Extensions.Logging;
using OTP.Repositories;
using OTP.Reports.Builders;

namespace OTP.Reports;

public sealed class DirectoryWordReport
{
    private static readonly int[] MaterialWidths = { 3000, 1200, 3000, 1800 };
    private static readonly int[] ProductWidths = { 1800, 3000, 4200 };
    private static readonly int[] WarehouseWidths = { 3500, 5500 };

    private readonly IMaterialRepository _materials;
    private readonly IProductRepository _products;
    private readonly IWarehouseRepository _warehouses;
    private readonly ILogger<DirectoryWordReport> _logger;

    public DirectoryWordReport(
        IMaterialRepository materials,
        IProductRepository products,
        IWarehouseRepository warehouses,
        ILogger<DirectoryWordReport> logger)
    {
        _materials = materials;
        _products = products;
        _warehouses = warehouses;
        _logger = logger;
    }

    public void Generate(string path, IReadOnlyCollection<DirectoryKind> kinds)
    {
        if (kinds.Count == 0)
        {
            throw new ArgumentException("Выберите хотя бы один справочник.");
        }

        _logger.LogInformation("Отчет «Справочники» (Word): файл {Path}, справочники {Kinds}", path, kinds);

        try
        {
            using var builder = new WordBuilder(path);
            builder
                .AddHeading("Справочники предприятия")
                .AddText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

            foreach (var kind in kinds.Distinct().OrderBy(kind => kind))//
            {
                AddDirectory(builder, kind);
            }
            
            builder.Build();
            _logger.LogInformation("Отчет «Справочники» (Word) сформирован: {Path}", path);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка формирования отчета «Справочники» (Word): {Path}", path);
            throw;
        }
    }

    private void AddDirectory(WordBuilder builder, DirectoryKind kind)
    {
        switch (kind)
        {
            case DirectoryKind.Materials:
                AddMaterials(builder);
                break;
            case DirectoryKind.Products:
                AddProducts(builder);
                break;
            case DirectoryKind.Warehouses:
                AddWarehouses(builder);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(kind));
        }
    }

    private void AddMaterials(WordBuilder builder)
    {
        var rows = _materials.GetAll()
            .Select(m => (IReadOnlyList<string>)new[]
            {
                m.Name,
                EnumNames.Get(m.Unit),
                EnumNames.Get(m.Properties),
                m.MinStock.ToString("0.###")
            })
            .ToList();//

        builder
            .AddHeading("Материалы и комплектующие")
            .AddTable(new[] { "Название", "Ед. изм.", "Свойства", "Мин. остаток" }, rows, MaterialWidths);
    }

    private void AddProducts(WordBuilder builder)
    {
        var materialNames = _materials.GetAll().ToDictionary(m => m.Id, m => m.Name);//

        var rows = _products.GetAll()
            .Select(p => (IReadOnlyList<string>)new[]
            {
                p.Article,
                p.Name,
                string.Join("; ", p.Norms.Select(n => $"{materialNames.GetValueOrDefault(n.MaterialId, "?")} × {n.QuantityPerUnit:0.###}"))
            })
            .ToList();

        builder
            .AddHeading("Номенклатура продукции")
            .AddTable(new[] { "Артикул", "Название", "Нормы расхода материалов" }, rows, ProductWidths);
    }

    private void AddWarehouses(WordBuilder builder)
    {
        var rows = _warehouses.GetAll()
            .Select(w => (IReadOnlyList<string>)new[] { w.Name, w.Address })
            .ToList();//

        builder
            .AddHeading("Склады")
            .AddTable(new[] { "Название", "Адрес" }, rows, WarehouseWidths);
    }
}
