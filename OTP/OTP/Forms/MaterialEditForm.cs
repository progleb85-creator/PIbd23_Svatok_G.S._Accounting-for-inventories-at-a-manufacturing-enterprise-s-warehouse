using OTP.Models.Enums;

namespace OTP.Forms;

public sealed class MaterialEditForm : EditDialogBase
{
    private readonly IMaterialRepository _materials;
    private readonly Material? _existing;
    private readonly TextBox _nameBox = new();
    private readonly ComboBox _unitBox = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly CheckedListBox _propertiesList = new() { CheckOnClick = true };
    private readonly NumericUpDown _minStockBox = new() { DecimalPlaces = 3, Maximum = 1_000_000_000 };

    public MaterialEditForm(IMaterialRepository materials, Material? existing)
        : base(existing is null ? "Новый материал" : "Редактирование материала", 320)
    {
        _materials = materials;
        _existing = existing;

        _unitBox.DisplayMember = nameof(ListItem<UnitOfMeasure>.Text);
        _unitBox.ValueMember = nameof(ListItem<UnitOfMeasure>.Value);
        _unitBox.DataSource = ListItems.FromEnum<UnitOfMeasure>(EnumNames.Get);

        var selected = existing?.Properties ?? MaterialProperties.None;

        foreach (var property in Enum.GetValues<MaterialProperties>().Where(p => p != MaterialProperties.None))
        {
            _propertiesList.Items.Add(new ListItem<MaterialProperties>(property, EnumNames.Get(property)), selected.HasFlag(property));
        }

        if (existing is not null)
        {
            _nameBox.Text = existing.Name;
            _unitBox.SelectedValue = existing.Unit;
            _minStockBox.Value = existing.MinStock;
        }

        AddRow("Название", _nameBox);
        AddRow("Единица измерения", _unitBox);
        AddRow("Свойства", _propertiesList, 100);
        AddRow("Минимальный остаток", _minStockBox);
    }

    public Material? Result { get; private set; }

    protected override void Apply()
    {
        if (_materials.NameExists(_nameBox.Text, _existing?.Id ?? 0))
        {
            throw new ArgumentException("Материал с таким названием уже существует.");
        }

        var unit = (UnitOfMeasure)_unitBox.SelectedValue!;
        var properties = _propertiesList.CheckedItems
            .Cast<ListItem<MaterialProperties>>()
            .Aggregate(MaterialProperties.None, (acc, item) => acc | item.Value);

        if (_existing is null)
        {
            Result = Material.Create(_nameBox.Text, unit, properties, _minStockBox.Value);
            return;
        }

        _existing.Update(_nameBox.Text, unit, properties, _minStockBox.Value);
        Result = _existing;
    }
}
