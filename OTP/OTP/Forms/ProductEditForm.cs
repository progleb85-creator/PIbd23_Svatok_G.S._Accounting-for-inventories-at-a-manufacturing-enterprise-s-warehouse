namespace OTP.Forms;

public sealed class ProductEditForm : EditDialogBase
{
    private readonly IProductRepository _products;
    private readonly Product? _existing;
    private readonly TextBox _articleBox = new();
    private readonly TextBox _nameBox = new();
    private readonly MaterialQuantityGrid _normsGrid;

    public ProductEditForm(IProductRepository products, IMaterialRepository materials, Product? existing)
        : base(existing is null ? "Новое изделие" : "Редактирование изделия", 420, 520)
    {
        _products = products;
        _existing = existing;
        _normsGrid = new MaterialQuantityGrid(materials.GetAll(), "Расход на единицу изделия");

        if (existing is not null)
        {
            _articleBox.Text = existing.Article;
            _nameBox.Text = existing.Name;
            _normsGrid.LoadRows(existing.Norms.Select(n => (n.MaterialId, n.QuantityPerUnit)));
        }

        AddRow("Артикул", _articleBox);
        AddRow("Название", _nameBox);
        AddRow("Нормы расхода", _normsGrid, stretch: true);
    }

    public Product? Result { get; private set; }

    protected override void Apply()
    {
        if (_products.ArticleExists(_articleBox.Text, _existing?.Id ?? 0))
        {
            throw new ArgumentException("Изделие с таким артикулом уже существует.");
        }

        var norms = _normsGrid.ReadRows().Select(r => ProductMaterial.Create(r.MaterialId, r.Quantity)).ToList();

        if (_existing is null)
        {
            Result = Product.Create(_nameBox.Text, _articleBox.Text, norms);
            return;
        }

        _existing.Update(_nameBox.Text, _articleBox.Text, norms);
        Result = _existing;
    }
}
