using OTP.Models.Enums;

namespace OTP.Forms;

public sealed class StockPieReportForm : EditDialogBase
{
    private readonly StockPiePdfReport _report;
    private readonly DateTimePicker _dateBox = new() { Format = DateTimePickerFormat.Short };
    private readonly ComboBox _typeBox = new() { DropDownStyle = ComboBoxStyle.DropDownList };

    public StockPieReportForm(StockPiePdfReport report)
        : base("Отчет: диаграмма движения материалов (PDF)", 150, 440, "Сформировать", false)
    {
        _report = report;

        _typeBox.DisplayMember = nameof(ListItem<MovementType>.Text);
        _typeBox.ValueMember = nameof(ListItem<MovementType>.Value);
        _typeBox.DataSource = ListItems.FromEnum<MovementType>(EnumNames.Get);

        AddRow("Дата", _dateBox);
        AddRow("Тип операции", _typeBox);
    }

    protected override void Apply()
    {
        var path = ReportDialogs.SelectPath(this, "Документ PDF (*.pdf)|*.pdf", "Диаграмма движения материалов.pdf");
        _report.Generate(path, _dateBox.Value, (MovementType)_typeBox.SelectedValue!);
        ReportDialogs.ShowDone(this, path);
    }
}
