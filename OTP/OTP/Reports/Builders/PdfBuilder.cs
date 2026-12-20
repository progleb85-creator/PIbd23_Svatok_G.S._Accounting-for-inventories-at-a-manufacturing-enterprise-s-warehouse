using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;

namespace OTP.Reports.Builders;

public sealed class PdfBuilder
{
    private const string FontName = "Arial";

    private readonly Document _document = new();
    private readonly Section _section;

    public PdfBuilder()
    {
        var normal = _document.Styles[StyleNames.Normal]!;
        normal.Font.Name = FontName;
        normal.Font.Size = 11;

        _section = _document.AddSection();
        _section.PageSetup.PageFormat = PageFormat.A4;
    }

    public PdfBuilder AddHeading(string text)
    {
        var paragraph = _section.AddParagraph(text);
        paragraph.Format.Font.Size = 16;
        paragraph.Format.Font.Bold = true;
        paragraph.Format.SpaceAfter = Unit.FromPoint(10);
        return this;
    }

    public PdfBuilder AddText(string text)
    {
        var paragraph = _section.AddParagraph(text);
        paragraph.Format.SpaceAfter = Unit.FromPoint(6);
        return this;
    }

    public PdfBuilder AddPieChart(IReadOnlyList<(string Label, double Value)> data)
    {
        if (data.Count == 0 || data.Sum(item => item.Value) <= 0)//
        {
            throw new ArgumentException("Нет данных для построения диаграммы.");
        }

        var chart = new Chart(ChartType.Pie2D)
        {
            Width = Unit.FromCentimeter(15),
            Height = Unit.FromCentimeter(10)
        };

        chart.SeriesCollection.AddSeries().Add(data.Select(item => item.Value).ToArray());//
        chart.XValues.AddXSeries().Add(data.Select(item => item.Label).ToArray());//
        chart.DataLabel.Type = DataLabelType.Percent;
        chart.DataLabel.Position = DataLabelPosition.OutsideEnd;
        chart.RightArea.AddLegend();

        _section.Add(chart);
        return this;
    }

    public void Save(string path)
    {
        var renderer = new PdfDocumentRenderer { Document = _document };
        renderer.RenderDocument();
        renderer.PdfDocument.Save(path);
    }

    internal object AddPieChart(List<(object, double)> data)
    {
        throw new NotImplementedException();
    }
}
