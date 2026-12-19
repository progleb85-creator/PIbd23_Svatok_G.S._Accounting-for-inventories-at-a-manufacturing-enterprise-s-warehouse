namespace OTP.Forms;

public sealed class PurchaseRequestCreateForm : EditDialogBase
{
    private readonly IPurchaseRequestRepository _requests;
    private readonly DateTimePicker _dateBox = new() { Format = DateTimePickerFormat.Short };
    private readonly ComboBox _materialBox = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _quantityBox = new() { DecimalPlaces = 3, Maximum = 1_000_000_000 };

    public PurchaseRequestCreateForm(IPurchaseRequestRepository requests, IMaterialRepository materials)
        : base("Новая заявка на закупку", 150)
    {
        _requests = requests;

        _materialBox.DisplayMember = nameof(Material.Name);
        _materialBox.ValueMember = nameof(Material.Id);
        _materialBox.DataSource = materials.GetAll();

        AddRow("Дата", _dateBox);
        AddRow("Материал", _materialBox);
        AddRow("Количество", _quantityBox);
    }

    protected override void Apply()
    {
        if (_materialBox.SelectedValue is not int materialId)
        {
            throw new ArgumentException("Выберите материал. Если материалов нет, сначала добавьте материал в справочнике.");
        }

        _requests.Add(PurchaseRequest.Create(_dateBox.Value.Date, materialId, _quantityBox.Value));
    }
}
