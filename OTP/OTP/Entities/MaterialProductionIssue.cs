using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace OTP.Entities;

public class MaterialProductionIssue
{
    [Key]
    public int Id { get; private set; }

    public int ProductionIssueId { get; private set; }

    [ForeignKey(nameof(Material))]
    public int MaterialId { get; private set; }

    public int Count { get; private set; }

    [Browsable(false)]
    [JsonIgnore]
    public Material? Material { get; private set; }

    public static MaterialProductionIssue CreateElement(int id, int materialId, int count)
    {
        return new MaterialProductionIssue
        {
            Id = id,
            MaterialId = materialId,
            Count = count
        };
    }
}
