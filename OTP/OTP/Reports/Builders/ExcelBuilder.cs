using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Color = DocumentFormat.OpenXml.Spreadsheet.Color;
using Font = DocumentFormat.OpenXml.Spreadsheet.Font;

namespace OTP.Reports.Builders;

public sealed class ExcelBuilder : IDisposable
{
    private const uint TitleStyle = 1;
    private const uint TextStyle = 2;
    private const uint HeaderStyle = 3;
    private const uint CellStyle = 4;
    private const uint NumberStyle = 5;
    private const uint TotalTextStyle = 6;
    private const uint TotalNumberStyle = 7;
    private const double MaxColumnWidth = 60;

    private readonly SpreadsheetDocument _document;
    private readonly WorksheetPart _worksheetPart;
    private readonly SheetData _sheetData = new();
    private readonly Dictionary<int, double> _columnWidths = new();
    private uint _nextRow = 1;
    private int _tableColumns;

    public ExcelBuilder(string path)
    {
        _document = SpreadsheetDocument.Create(path, SpreadsheetDocumentType.Workbook);

        var workbookPart = _document.AddWorkbookPart();
        workbookPart.Workbook = new Workbook();

        _worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
        _worksheetPart.Worksheet = new Worksheet(_sheetData);

        workbookPart.AddNewPart<WorkbookStylesPart>().Stylesheet = CreateStylesheet();
        workbookPart.Workbook.AppendChild(new Sheets(new Sheet
        {
            Id = workbookPart.GetIdOfPart(_worksheetPart),
            SheetId = 1,
            Name = "Отчет"
        }));
    }

    public ExcelBuilder AddTitle(string text)
    {
        AppendRow(new object?[] { text }, TitleStyle, TitleStyle, false);
        return this;
    }

    public ExcelBuilder AddText(string text)
    {
        AppendRow(new object?[] { text }, TextStyle, TextStyle, false);
        return this;
    }

    public ExcelBuilder AddTable(IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<object?>> rows)
    {
        if (headers.Count == 0)
        {
            throw new ArgumentException("Таблица должна содержать хотя бы одну колонку.");
        }

        var materialized = rows.ToList();//

        if (materialized.Any(row => row.Count != headers.Count))
        {
            throw new ArgumentException("Число ячеек в каждой строке должно совпадать с числом колонок таблицы.");
        }

        _nextRow++;
        _tableColumns = headers.Count;

        AppendRow(headers.Cast<object?>().ToList(), HeaderStyle, HeaderStyle, true);

        foreach (var row in materialized)
        {
            AppendRow(row, CellStyle, NumberStyle, true);
        }

        return this;
    }

    public ExcelBuilder AddTotalRow(IReadOnlyList<object?> values)
    {
        if (_tableColumns == 0)
        {
            throw new InvalidOperationException("Строку «Итого» можно добавить только после таблицы.");
        }

        if (values.Count != _tableColumns)
        {
            throw new ArgumentException("Число ячеек строки «Итого» должно совпадать с числом колонок таблицы.");
        }

        AppendRow(values, TotalTextStyle, TotalNumberStyle, true);
        return this;
    }

    public void Build()
    {
        if (_columnWidths.Count > 0)
        {
            var columns = new Columns(_columnWidths.OrderBy(pair => pair.Key).Select(pair => new Column//
            {
                Min = (uint)pair.Key + 1,
                Max = (uint)pair.Key + 1,
                Width = Math.Min(pair.Value, MaxColumnWidth),
                CustomWidth = true
            }));
            _worksheetPart.Worksheet.InsertAt(columns, 0);
        }

        _worksheetPart.Worksheet.Save();
        _document.WorkbookPart!.Workbook.Save();
        _document.Dispose();
    }

    public void Dispose() => _document.Dispose();

    private static string GetColumnName(int index)
    {
        var name = string.Empty;
        var number = index;

        do
        {
            name = (char)('A' + number % 26) + name;
            number = number / 26 - 1;
        }
        while (number >= 0);

        return name;
    }

    private static Stylesheet CreateStylesheet()
    {
        static T Side<T>() where T : BorderPropertiesType, new()
            => new T { Style = BorderStyleValues.Thin, Color = new Color { Auto = true } };

        var fonts = new Fonts(
            new Font(new FontSize { Val = 11 }, new FontName { Val = "Calibri" }),
            new Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Calibri" }),
            new Font(new Bold(), new FontSize { Val = 14 }, new FontName { Val = "Calibri" }));

        var fills = new Fills(
            new Fill(new PatternFill { PatternType = PatternValues.None }),
            new Fill(new PatternFill { PatternType = PatternValues.Gray125 }));

        var borders = new Borders(
            new Border(),
            new Border(Side<LeftBorder>(), Side<RightBorder>(), Side<TopBorder>(), Side<BottomBorder>(), new DiagonalBorder()));

        var formats = new CellFormats(
            new CellFormat(),
            new CellFormat { FontId = 2, ApplyFont = true },
            new CellFormat { FontId = 0, ApplyFont = true },
            Bordered(1, HorizontalAlignmentValues.Center, 0),
            Bordered(0, HorizontalAlignmentValues.Left, 0),
            Bordered(0, HorizontalAlignmentValues.Right, 4),
            Bordered(1, HorizontalAlignmentValues.Left, 0),
            Bordered(1, HorizontalAlignmentValues.Right, 4));

        return new Stylesheet(fonts, fills, borders, formats);
    }

    private static CellFormat Bordered(uint fontId, HorizontalAlignmentValues alignment, uint numberFormatId)
        => new(new Alignment { Horizontal = alignment, Vertical = VerticalAlignmentValues.Center, WrapText = true })
        {
            FontId = fontId,
            BorderId = 1,
            NumberFormatId = numberFormatId,
            ApplyFont = true,
            ApplyBorder = true,
            ApplyAlignment = true,
            ApplyNumberFormat = numberFormatId != 0
        };

    private void AppendRow(IReadOnlyList<object?> values, uint textStyle, uint numberStyle, bool trackWidth)
    {
        var row = new Row { RowIndex = _nextRow };
        row.Append(values.Select((value, index) => CreateCell(value, index, textStyle, numberStyle)));//
        _sheetData.Append(row);

        if (trackWidth)
        {
            foreach (var (value, index) in values.Select((value, index) => (value, index)))
            {
                var length = value is decimal number ? number.ToString("N2").Length : value?.ToString()?.Length ?? 0;
                _columnWidths[index] = Math.Max(_columnWidths.GetValueOrDefault(index), length + 3);
            }
        }

        _nextRow++;
    }

    private Cell CreateCell(object? value, int index, uint textStyle, uint numberStyle)
    {
        var reference = $"{GetColumnName(index)}{_nextRow}";

        if (value is decimal number)
        {
            return new Cell
            {
                CellReference = reference,
                StyleIndex = numberStyle,
                DataType = CellValues.Number,
                CellValue = new CellValue(number.ToString(CultureInfo.InvariantCulture))
            };
        }

        return new Cell
        {
            CellReference = reference,
            StyleIndex = textStyle,
            DataType = CellValues.InlineString,
            InlineString = new InlineString(new Text(value?.ToString() ?? string.Empty))
        };
    }
}
