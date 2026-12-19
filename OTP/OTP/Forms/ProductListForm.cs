namespace OTP.Forms;

public sealed class ProductListForm : ListFormBase<Product>
{
    private readonly IProductRepository _products;
    private readonly IMaterialRepository _materials;

    public ProductListForm(IProductRepository products, IMaterialRepository materials)
        : base("Номенклатура продукции", new[] { "Артикул", "Название", "Нормы расхода материалов" }, true)
    {
        _products = products;
        _materials = materials;
    }

    protected override IReadOnlyList<Product> GetItems() => _products.GetAll();

    protected override object[] ToRow(Product item) => new object[]
    {
        item.Article,
        item.Name,
        string.Join("; ", item.Norms.Select(n => $"{_materials.GetById(n.MaterialId)?.Name ?? "?"} × {n.QuantityPerUnit}"))
    };

    protected override bool Create()
    {
        using var dialog = new ProductEditForm(_products, _materials, null);

        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Result is null)
        {
            return false;
        }

        _products.Add(dialog.Result);
        return true;
    }

    protected override bool Edit(Product item)
    {
        using var dialog = new ProductEditForm(_products, _materials, item);

        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Result is null)
        {
            return false;
        }

        _products.Update(dialog.Result);
        return true;
    }

    protected override bool Remove(Product item)
    {
        _products.Delete(item.Id);
        return true;
    }
}
