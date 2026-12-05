using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OTP.Entities;

public class Product
{
    [Key]
    public int Id { get; private set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; private set; } = string.Empty;

    [Required]
    [Column(TypeName = "varchar(30)")]
    public string Article { get; private set; } = string.Empty;

    [Required]
    [Column(TypeName = "text")]
    public string Description { get; private set; } = string.Empty;

    public static Product CreateEntity(int id, string name, string article, string description)
    {
        return new Product
        {
            Id = id,
            Name = name ?? string.Empty,
            Article = article ?? string.Empty,
            Description = description ?? string.Empty
        };
    }
}
