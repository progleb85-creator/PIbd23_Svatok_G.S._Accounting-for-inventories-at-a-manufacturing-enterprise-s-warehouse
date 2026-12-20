namespace OTP.Forms;

public sealed class StockMovementListForm : ListFormBase<StockMovement>
{
    private readonly IMaterialRepository _materials;
    private readonly IWarehouseRepository _warehouses;
    private readonly IStockMovementRepository _movements;
    private readonly IPurchaseRequestRepository _requests;

    public StockMovementListForm(
        IMaterialRepository materials,
        IWarehouseRepository warehouses,
        IStockMovementRepository movements,
        IPurchaseRequestRepository requests)
        : base("Движение материалов", new[] { "Дата", "Тип операции", "Склад", "Материалы" }, false)
    {
        _materials = materials;
        _warehouses = warehouses;
        _movements = movements;
        _requests = requests;
    }

    protected override IReadOnlyList<StockMovement> GetItems() => _movements.GetAll();

    protected override object[] ToRow(StockMovement item) => new object[]
    {
        item.Date.ToShortDateString(),
        EnumNames.Get(item.Type),
        _warehouses.GetById(item.WarehouseId)?.Name ?? "?",
        string.Join("; ", item.Items.Select(i => $"{_materials.GetById(i.MaterialId)?.Name ?? "?"} — {i.Quantity}"))
    };

    protected override bool Create()
    {
        using var dialog = new StockMovementCreateForm(_materials, _warehouses, _movements, _requests);
        return dialog.ShowDialog(this) == DialogResult.OK;
    }
}
