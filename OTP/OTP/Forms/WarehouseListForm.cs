namespace OTP.Forms;

public sealed class WarehouseListForm : ListFormBase<Warehouse>
{
    private readonly IWarehouseRepository _warehouses;

    public WarehouseListForm(IWarehouseRepository warehouses)
        : base("Склады", new[] { "Название", "Адрес" }, true)
    {
        _warehouses = warehouses;
    }

    protected override IReadOnlyList<Warehouse> GetItems() => _warehouses.GetAll();

    protected override object[] ToRow(Warehouse item) => new object[] { item.Name, item.Address };

    protected override bool Create()
    {
        using var dialog = new WarehouseEditForm(_warehouses, null);

        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Result is null)
        {
            return false;
        }

        _warehouses.Add(dialog.Result);
        return true;
    }

    protected override bool Edit(Warehouse item)
    {
        using var dialog = new WarehouseEditForm(_warehouses, item);

        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Result is null)
        {
            return false;
        }

        _warehouses.Update(dialog.Result);
        return true;
    }

    protected override bool Remove(Warehouse item)
    {
        _warehouses.Delete(item.Id);
        return true;
    }
}
