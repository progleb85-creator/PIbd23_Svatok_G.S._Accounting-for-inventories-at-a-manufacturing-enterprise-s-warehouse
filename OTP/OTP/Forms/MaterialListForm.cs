namespace OTP.Forms;

public sealed class MaterialListForm : ListFormBase<Material>
{
    private readonly IMaterialRepository _materials;
    private readonly IStockMovementRepository _movements;

    public MaterialListForm(IMaterialRepository materials, IStockMovementRepository movements)
        : base(
            "Материалы и комплектующие",
            new[] { "Название", "Ед. изм.", "Свойства", "Мин. остаток", "Остаток", "Процент брака, %" },
            true)
    {
        _materials = materials;
        _movements = movements;
    }

    protected override IReadOnlyList<Material> GetItems() => _materials.GetAll();

    protected override object[] ToRow(Material item)
    {
        return new object[]
    {
        item.Name,
        EnumNames.Get(item.Unit),
        EnumNames.Get(item.Properties),
        item.MinStock,
        _movements.GetBalance(item.Id),
        Math.Round(_movements.GetDefectPercent(item.Id), 2)
    };
    }

    protected override bool Create()
    {
        using var dialog = new MaterialEditForm(_materials, null);

        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Result is null)
        {
            return false;
        }

        _materials.Add(dialog.Result);
        return true;
    }

    protected override bool Edit(Material item)
    {
        using var dialog = new MaterialEditForm(_materials, item);

        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Result is null)
        {
            return false;
        }

        _materials.Update(dialog.Result);
        return true;
    }

    protected override bool Remove(Material item)
    {
        _materials.Delete(item.Id);
        return true;
    }
}
