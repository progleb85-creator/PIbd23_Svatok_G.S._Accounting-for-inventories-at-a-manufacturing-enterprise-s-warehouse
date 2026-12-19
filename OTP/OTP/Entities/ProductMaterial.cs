using System.ComponentModel.DataAnnotations.Schema;

namespace OTP.Entities;

public sealed class ProductMaterial
{
    private ProductMaterial()
    {
    }

    public int ProductId { get; private set; }

    public int MaterialId { get; private set; }

    [Column(TypeName = "numeric(18,3)")]
    public decimal QuantityPerUnit { get; private set; }

    [ForeignKey(nameof(MaterialId))]
    public Material? Material { get; private set; }

    public static ProductMaterial Create(int materialId, decimal quantityPerUnit)
        => new()
        {
            MaterialId = Guard.Selected(materialId, "Материал"),
            QuantityPerUnit = Guard.Positive(quantityPerUnit, "Норма расхода")
        };
}
