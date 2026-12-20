using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace OTP.Entities;

public class ProductionIssue
{
    [Key]
    public int Id { get; private set; }

    [ForeignKey(nameof(Product))]
    public int ProductId { get; private set; }

    [ForeignKey(nameof(Warehouse))]
    public int WarehouseId { get; private set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime IssueDate { get; private set; }

    [Browsable(false)]
    [JsonIgnore]
    public Product? Product { get; private set; }

    [Browsable(false)]
    [JsonIgnore]
    public Warehouse? Warehouse { get; private set; }

    [Browsable(false)]
    public ICollection<MaterialProductionIssue> Materials { get; private set; } = new List<MaterialProductionIssue>();

    public static ProductionIssue CreateOperation(int id, int productId, int warehouseId,
        IEnumerable<MaterialProductionIssue> materials)
    {
        return new ProductionIssue
        {
            Id = id,
            ProductId = productId,
            WarehouseId = warehouseId,
            IssueDate = DateTime.Now,
            Materials = materials?.ToList() ?? new List<MaterialProductionIssue>()
        };
    }
}
