using OTP.Entities.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OTP.Entities;

public class Material
{
    [Key]
    public int Id { get; private set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; private set; } = string.Empty;

    public MaterialType MaterialType { get; private set; }

    public StorageCondition StorageCondition { get; private set; }

    [Required]
    [Column(TypeName = "varchar(20)")]
    public string Unit { get; private set; } = string.Empty;

    public int MinimumStock { get; private set; }

    public static Material CreateEntity(int id, string name, MaterialType materialType,
        StorageCondition storageCondition, string unit, int minimumStock)
    {
        return new Material
        {
            Id = id,
            Name = name ?? string.Empty,
            MaterialType = materialType,
            StorageCondition = storageCondition,
            Unit = unit ?? string.Empty,
            MinimumStock = minimumStock
        };
    }
}
