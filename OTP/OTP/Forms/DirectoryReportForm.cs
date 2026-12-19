namespace OTP.Forms;

public sealed class DirectoryReportForm : EditDialogBase
{
    private readonly DirectoryWordReport _report;
    private readonly CheckBox _materialsBox = new() { Text = "Материалы и комплектующие", Checked = true, AutoSize = true };
    private readonly CheckBox _productsBox = new() { Text = "Номенклатура продукции", Checked = true, AutoSize = true };
    private readonly CheckBox _warehousesBox = new() { Text = "Склады", Checked = true, AutoSize = true };

    public DirectoryReportForm(DirectoryWordReport report)
        : base("Отчет: выгрузка справочников (Word)", 190, 440, "Сформировать", false)
    {
        _report = report;

        var panel = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false };
        panel.Controls.AddRange(new Control[] { _materialsBox, _productsBox, _warehousesBox });

        AddRow("Справочники", panel, 90);
    }

    protected override void Apply()
    {
        var kinds = new List<DirectoryKind>();

        if (_materialsBox.Checked)
        {
            kinds.Add(DirectoryKind.Materials);
        }

        if (_productsBox.Checked)
        {
            kinds.Add(DirectoryKind.Products);
        }

        if (_warehousesBox.Checked)
        {
            kinds.Add(DirectoryKind.Warehouses);
        }

        if (kinds.Count == 0)
        {
            throw new ArgumentException("Выберите хотя бы один справочник.");
        }

        var path = ReportDialogs.SelectPath(this, "Документ Word (*.docx)|*.docx", "Справочники.docx");
        _report.Generate(path, kinds);
        ReportDialogs.ShowDone(this, path);
    }
}
