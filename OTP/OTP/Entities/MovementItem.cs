using System.ComponentModel.DataAnnotations.Schema;

namespace OTP.Entities;

public sealed class MovementItem
{
    private MovementItem()
    {
    }

    public int StockMovementId { get; private set; }

    public int MaterialId { get; private set; }

    [Column(TypeName = "numeric(18,3)")]
    public decimal Quantity { get; private set; }

    [ForeignKey(nameof(StockMovementId))]
    public StockMovement? Movement { get; private set; }

    [ForeignKey(nameof(MaterialId))]
    public Material? Material { get; private set; }

    public static MovementItem Create(int materialId, decimal quantity)
        => new()
        {
            MaterialId = Guard.Selected(materialId, "Материал"),
            Quantity = Guard.Positive(quantity, "Количество")
        };
}
