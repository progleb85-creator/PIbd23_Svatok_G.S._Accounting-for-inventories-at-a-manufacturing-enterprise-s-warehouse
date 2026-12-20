using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace OTP.Entities;

public class DefectReturn
{
    [Key]
    public int Id { get; private set; }

    [ForeignKey(nameof(Material))]
    public int MaterialId { get; private set; }

    [ForeignKey(nameof(Warehouse))]
    public int WarehouseId { get; private set; }

    public int Count { get; private set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime ReturnDate { get; private set; }

    [Browsable(false)]
    [JsonIgnore]
    public Material? Material { get; private set; }

    [Browsable(false)]
    [JsonIgnore]
    public Warehouse? Warehouse { get; private set; }

    public static DefectReturn CreateOperation(int id, int materialId, int warehouseId, int count)
    {
        return new DefectReturn
        {
            Id = id,
            MaterialId = materialId,
            WarehouseId = warehouseId,
            Count = count,
            ReturnDate = DateTime.Now
        };
    }
}
