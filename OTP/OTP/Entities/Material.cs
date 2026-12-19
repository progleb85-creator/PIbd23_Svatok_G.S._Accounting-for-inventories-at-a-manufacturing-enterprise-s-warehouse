using Microsoft.EntityFrameworkCore;
using OTP.Entities.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OTP.Entities;

[Index(nameof(Name), IsUnique = true)]
public sealed class Material : Entity
{
    private Material()
    {
    }

    [Required]
    [MaxLength(200)]
    public string Name { get; private set; } = string.Empty;

    public UnitOfMeasure Unit { get; private set; }

    public MaterialProperties Properties { get; private set; }

    [Column(TypeName = "numeric(18,3)")]
    public decimal MinStock { get; private set; }

    public static Material Create(string name, UnitOfMeasure unit, MaterialProperties properties, decimal minStock)
    {
        var material = new Material();
        material.Update(name, unit, properties, minStock);
        return material;
    }

    public void Update(string name, UnitOfMeasure unit, MaterialProperties properties, decimal minStock)
    {
        var validName = Guard.NotBlank(name, "Название");
        var validMinStock = Guard.NotNegative(minStock, "Минимальный остаток");

        Name = validName;
        Unit = unit;
        Properties = properties;
        MinStock = validMinStock;
    }
}