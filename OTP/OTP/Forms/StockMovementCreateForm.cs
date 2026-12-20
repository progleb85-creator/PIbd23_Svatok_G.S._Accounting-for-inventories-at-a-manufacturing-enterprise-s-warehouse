using OTP.Models.Enums;

namespace OTP.Forms;

public sealed class StockMovementCreateForm : EditDialogBase
{
    private readonly IMaterialRepository _materials;
    private readonly IStockMovementRepository _movements;
    private readonly IPurchaseRequestRepository _requests;
    private readonly DateTimePicker _dateBox = new() { Format = DateTimePickerFormat.Short };
    private readonly ComboBox _typeBox = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _warehouseBox = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly MaterialQuantityGrid _itemsGrid;

    public StockMovementCreateForm(
        IMaterialRepository materials,
        IWarehouseRepository warehouses,
        IStockMovementRepository movements,
        IPurchaseRequestRepository requests)
        : base("Новое движение материалов", 460, 540)
    {
        _materials = materials;
        _movements = movements;
        _requests = requests;
        _itemsGrid = new MaterialQuantityGrid(materials.GetAll(), "Количество");

        _typeBox.DisplayMember = nameof(ListItem<MovementType>.Text);
        _typeBox.ValueMember = nameof(ListItem<MovementType>.Value);
        _typeBox.DataSource = ListItems.FromEnum<MovementType>(EnumNames.Get);

        _warehouseBox.DisplayMember = nameof(Warehouse.Name);
        _warehouseBox.ValueMember = nameof(Warehouse.Id);
        _warehouseBox.DataSource = warehouses.GetAll();

        AddRow("Дата", _dateBox);
        AddRow("Тип операции", _typeBox);
        AddRow("Склад", _warehouseBox);
        AddRow("Материалы", _itemsGrid, stretch: true);
    }

    protected override void Apply()
    {
        if (_warehouseBox.SelectedValue is not int warehouseId)
        {
            throw new ArgumentException("Выберите склад. Если складов нет, сначала добавьте склад в справочнике.");
        }

        var type = (MovementType)_typeBox.SelectedValue!;
        var items = _itemsGrid.ReadRows().Select(r => MovementItem.Create(r.MaterialId, r.Quantity)).ToList();
        var movement = StockMovement.Create(_dateBox.Value.Date, type, warehouseId, items);

        if (type == MovementType.IssueToProduction)
        {
            EnsureEnoughStock(movement);
        }

        _movements.Add(movement);

        if (type == MovementType.Receipt)
        {
            CloseRequests(movement);
        }
        else if (type == MovementType.IssueToProduction)
        {
            CreateRequestsForLowStock(movement);
        }
    }

    private void EnsureEnoughStock(StockMovement movement)
    {
        foreach (var item in movement.Items)
        {
            var balance = _movements.GetBalance(item.MaterialId, movement.WarehouseId);

            if (balance < item.Quantity)
            {
                var name = _materials.GetById(item.MaterialId)?.Name ?? "?";
                throw new ArgumentException($"Недостаточно материала «{name}» на складе: остаток {balance}, требуется {item.Quantity}.");
            }
        }
    }

    private void CloseRequests(StockMovement movement)
    {
        foreach (var item in movement.Items)
        {
            _requests.CloseOpenRequests(item.MaterialId);
        }
    }

    private void CreateRequestsForLowStock(StockMovement movement)
    {
        var created = new List<string>();

        foreach (var item in movement.Items)
        {
            var material = _materials.GetById(item.MaterialId);

            if (material is null)
            {
                continue;
            }

            var balance = _movements.GetBalance(material.Id);

            if (balance >= material.MinStock || _requests.HasOpenRequest(material.Id))
            {
                continue;
            }

            var quantity = material.MinStock * 2 - balance;
            _requests.Add(PurchaseRequest.Create(DateTime.Today, material.Id, quantity));
            created.Add($"{material.Name} — {quantity} {EnumNames.Get(material.Unit)}");
        }

        if (created.Count > 0)
        {
            MessageBox.Show(
                this,
                "Остаток ниже минимального. Сформированы заявки на закупку:\n" + string.Join("\n", created),
                "Заявки на закупку",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
