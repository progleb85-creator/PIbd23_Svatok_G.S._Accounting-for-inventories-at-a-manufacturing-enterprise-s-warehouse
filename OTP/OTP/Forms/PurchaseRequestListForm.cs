namespace OTP.Forms;

public sealed class PurchaseRequestListForm : ListFormBase<PurchaseRequest>
{
    private readonly IPurchaseRequestRepository _requests;
    private readonly IMaterialRepository _materials;

    public PurchaseRequestListForm(IPurchaseRequestRepository requests, IMaterialRepository materials)
        : base("Заявки на закупку", new[] { "Дата", "Материал", "Количество", "Статус" }, false)
    {
        _requests = requests;
        _materials = materials;
    }

    protected override IReadOnlyList<PurchaseRequest> GetItems() => _requests.GetAll();

    protected override object[] ToRow(PurchaseRequest item)
    {
        var material = _materials.GetById(item.MaterialId);

        return new object[]
        {
            item.Date.ToShortDateString(),
            material?.Name ?? "?",
            material is null ? item.Quantity.ToString() : $"{item.Quantity} {EnumNames.Get(material.Unit)}",
            EnumNames.Get(item.Status)
        };
    }

    protected override bool Create()
    {
        using var dialog = new PurchaseRequestCreateForm(_requests, _materials);
        return dialog.ShowDialog(this) == DialogResult.OK;
    }
}
