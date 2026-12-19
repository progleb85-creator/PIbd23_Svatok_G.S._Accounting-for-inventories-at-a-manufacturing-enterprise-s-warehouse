using OTP.Entities.Enums;
using System.ComponentModel.DataAnnotations.Schema;


namespace OTP.Entities;

public sealed class PurchaseRequest : Entity
{
    private PurchaseRequest()
    {
    }

    [Column(TypeName = "date")]
    public DateTime Date { get; private set; }

    public int MaterialId { get; private set; }

    [ForeignKey(nameof(MaterialId))]
    public Material? Material { get; private set; }

    [Column(TypeName = "numeric(18,3)")]
    public decimal Quantity { get; private set; }

    public RequestStatus Status { get; private set; }

    public static PurchaseRequest Create(DateTime date, int materialId, decimal quantity)
        => new()
        {
            Date = date,
            MaterialId = Guard.Selected(materialId, "Материал"),
            Quantity = Guard.Positive(quantity, "Количество"),
            Status = RequestStatus.Open
        };
}
