namespace OTP.Forms;

public sealed class WarehouseEditForm : EditDialogBase
{
    private readonly IWarehouseRepository _warehouses;
    private readonly Warehouse? _existing;
    private readonly TextBox _nameBox = new();
    private readonly TextBox _addressBox = new();

    public WarehouseEditForm(IWarehouseRepository warehouses, Warehouse? existing)
        : base(existing is null ? "Новый склад" : "Редактирование склада", 140)
    {
        _warehouses = warehouses;
        _existing = existing;

        if (existing is not null)
        {
            _nameBox.Text = existing.Name;
            _addressBox.Text = existing.Address;
        }

        AddRow("Название", _nameBox);
        AddRow("Адрес", _addressBox);
    }

    public Warehouse? Result { get; private set; }

    protected override void Apply()
    {
        if (_warehouses.NameExists(_nameBox.Text, _existing?.Id ?? 0))
        {
            throw new ArgumentException("Склад с таким названием уже существует.");
        }

        if (_existing is null)
        {
            Result = Warehouse.Create(_nameBox.Text, _addressBox.Text);
            return;
        }

        _existing.Update(_nameBox.Text, _addressBox.Text);
        Result = _existing;
    }
}
