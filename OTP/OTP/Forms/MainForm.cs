namespace OTP.Forms;

public sealed class MainForm : Form
{
    public MainForm(
        Func<MaterialListForm> materialListFactory,
        Func<ProductListForm> productListFactory,
        Func<WarehouseListForm> warehouseListFactory,
        Func<StockMovementListForm> movementListFactory,
        Func<PurchaseRequestListForm> requestListFactory,
        Func<DirectoryReportForm> directoryReportFactory,
        Func<OperationsReportForm> operationsReportFactory,
        Func<StockPieReportForm> stockPieReportFactory)
    {
        Text = "Учет материальных запасов на складе производственного предприятия";
        ClientSize = new Size(900, 560);
        StartPosition = FormStartPosition.CenterScreen;
        BackgroundImage = Properties.Resources.b120e9f9_a1c5_4044_a0e3_8168ec75d463;
        BackgroundImageLayout = ImageLayout.Stretch;

        var catalogsMenu = new ToolStripMenuItem("Справочники");
        catalogsMenu.DropDownItems.Add(CreateMenuItem("Материалы и комплектующие", materialListFactory));
        catalogsMenu.DropDownItems.Add(CreateMenuItem("Номенклатура продукции", productListFactory));
        catalogsMenu.DropDownItems.Add(CreateMenuItem("Склады", warehouseListFactory));

        var operationsMenu = new ToolStripMenuItem("Операции");
        operationsMenu.DropDownItems.Add(CreateMenuItem("Движение материалов", movementListFactory));
        operationsMenu.DropDownItems.Add(CreateMenuItem("Заявки на закупку", requestListFactory));

        var reportsMenu = new ToolStripMenuItem("Отчеты");
        reportsMenu.DropDownItems.Add(CreateMenuItem("Выгрузка справочников (Word)", directoryReportFactory));
        reportsMenu.DropDownItems.Add(CreateMenuItem("Операции по материалам (Excel)", operationsReportFactory));
        reportsMenu.DropDownItems.Add(CreateMenuItem("Диаграмма движения материалов (PDF)", stockPieReportFactory));

        var menu = new MenuStrip();
        menu.Items.AddRange(new ToolStripItem[] { catalogsMenu, operationsMenu, reportsMenu });

        MainMenuStrip = menu;
        Controls.Add(menu);
    }

    private ToolStripMenuItem CreateMenuItem<TForm>(string text, Func<TForm> factory) where TForm : Form
    {
        var item = new ToolStripMenuItem(text);
        item.Click += (_, _) =>
        {
            using var form = factory();
            form.ShowDialog(this);
        };

        return item;
    }

    private void InitializeComponent()
    {
        SuspendLayout();
        // 
        // MainForm
        // 
        BackgroundImage = Properties.Resources.b120e9f9_a1c5_4044_a0e3_8168ec75d463;
        BackgroundImageLayout = ImageLayout.Stretch;
        ClientSize = new Size(284, 261);
        Name = "MainForm";
        ResumeLayout(false);

    }
}
