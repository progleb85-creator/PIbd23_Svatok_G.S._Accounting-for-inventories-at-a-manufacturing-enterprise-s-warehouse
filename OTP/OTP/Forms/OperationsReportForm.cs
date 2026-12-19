namespace OTP.Forms;

public sealed class OperationsReportForm : EditDialogBase
{
    private readonly OperationsExcelReport _report;
    private readonly DateTimePicker _fromBox = new() { Format = DateTimePickerFormat.Short };
    private readonly DateTimePicker _toBox = new() { Format = DateTimePickerFormat.Short };
    private readonly ComboBox _materialBox = new() { DropDownStyle = ComboBoxStyle.DropDownList };

    public OperationsReportForm(OperationsExcelReport report, IMaterialRepository materials)
        : base("Отчет: операции по материалам (Excel)", 190, 440, "Сформировать", false)
    {
        _report = report;

        _fromBox.Value = DateTime.Today.AddMonths(-1);
        _toBox.Value = DateTime.Today;

        var items = new List<ListItem<int?>> { new(null, "Все материалы") };
        items.AddRange(materials.GetAll().Select(m => new ListItem<int?>(m.Id, m.Name)));//

        _materialBox.DisplayMember = nameof(ListItem<int?>.Text);
        _materialBox.ValueMember = nameof(ListItem<int?>.Value);
        _materialBox.DataSource = items;

        AddRow("Период с", _fromBox);
        AddRow("Период по", _toBox);
        AddRow("Материал", _materialBox);
    }

    protected override void Apply()
    {
        if (_fromBox.Value.Date > _toBox.Value.Date)
        {
            throw new ArgumentException("Дата начала периода позже даты окончания.");
        }

        var path = ReportDialogs.SelectPath(this, "Книга Excel (*.xlsx)|*.xlsx", "Операции по материалам.xlsx");
        _report.Generate(path, _fromBox.Value, _toBox.Value, (int?)_materialBox.SelectedValue);
        ReportDialogs.ShowDone(this, path);
    }
}
