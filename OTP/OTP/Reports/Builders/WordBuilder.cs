using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace OTP.Reports.Builders;

public sealed class WordBuilder : IDisposable
{
    private const string FontName = "Times New Roman";
    private const string HeadingSize = "32";
    private const string TextSize = "24";

    private readonly WordprocessingDocument _document;
    private readonly Body _body;

    public WordBuilder(string path)
    {
        _document = WordprocessingDocument.Create(path, WordprocessingDocumentType.Document);
        var mainPart = _document.AddMainDocumentPart();
        mainPart.Document = new Document(new Body());
        _body = mainPart.Document.Body!;
    }

    public WordBuilder AddHeading(string text)
    {
        _body.Append(CreateParagraph(text, true, HeadingSize));
        return this;
    }

    public WordBuilder AddText(string text)
    {
        _body.Append(CreateParagraph(text, false, TextSize));
        return this;
    }

    public WordBuilder AddTable(
        IReadOnlyList<string> headers,
        IEnumerable<IReadOnlyList<string>> rows,
        IReadOnlyList<int> columnWidths)
    {
        if (columnWidths.Count != headers.Count)
        {
            throw new ArgumentException("Число ширин колонок должно совпадать с числом колонок таблицы.");
        }

        var allRows = new[] { headers }.Concat(rows).ToList();//

        if (allRows.Any(row => row.Count != headers.Count))
        {
            throw new ArgumentException("Число ячеек в каждой строке должно совпадать с числом колонок таблицы.");
        }

        var table = new Table(
            CreateTableProperties(),
            new TableGrid(columnWidths.Select(width => new GridColumn { Width = width.ToString() })));

        table.Append(CreateRow(allRows.First(), columnWidths, true));

        foreach (var row in allRows.Skip(1))
        {
            table.Append(CreateRow(row, columnWidths, false));
        }

        _body.Append(table);
        _body.Append(new Paragraph());
        return this;
    }

    public void Build()
    {
        _document.MainDocumentPart!.Document.Save();
        _document.Dispose();
    }

    public void Dispose() => _document.Dispose();

    private static Paragraph CreateParagraph(string text, bool bold, string size)
    {
        var runProperties = new RunProperties();
        runProperties.Append(new RunFonts { Ascii = FontName, HighAnsi = FontName, ComplexScript = FontName });

        if (bold)
        {
            runProperties.Append(new Bold());
        }

        runProperties.Append(new FontSize { Val = size });

        return new Paragraph(
            new ParagraphProperties(new SpacingBetweenLines { After = "120" }),
            new Run(runProperties, new Text(text) { Space = SpaceProcessingModeValues.Preserve }));
    }

    private static TableProperties CreateTableProperties()
    {
        static BorderType Border<T>() where T : BorderType, new()
            => new T { Val = BorderValues.Single, Size = 4, Space = 0, Color = "000000" };

        return new TableProperties(
            new TableWidth { Type = TableWidthUnitValues.Auto, Width = "0" },
            new TableBorders(
                Border<TopBorder>(),
                Border<LeftBorder>(),
                Border<BottomBorder>(),
                Border<RightBorder>(),
                Border<InsideHorizontalBorder>(),
                Border<InsideVerticalBorder>()),
            new TableLayout { Type = TableLayoutValues.Fixed });
    }

    private static TableRow CreateRow(IReadOnlyList<string> values, IReadOnlyList<int> widths, bool bold)
        => new(values.Select((value, index) => CreateCell(value, widths[index], bold)));

    private static TableCell CreateCell(string text, int width, bool bold)
        => new(
            new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = width.ToString() }),
            CreateParagraph(text, bold, TextSize));
}
