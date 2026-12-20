using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace OTP.Entities;

public class PurchaseRequest
{
    [Key]
    public int Id { get; private set; }

    [ForeignKey(nameof(Material))]
    public int MaterialId { get; private set; }

    public int Count { get; private set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime RequestDate { get; private set; }

    [Browsable(false)]
    [JsonIgnore]
    public Material? Material { get; private set; }

    public static PurchaseRequest CreateOperation(int id, int materialId, int count)
    {
        return new PurchaseRequest
        {
            Id = id,
            MaterialId = materialId,
            Count = count,
            RequestDate = DateTime.Now
        };
    }
}
