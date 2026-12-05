using System.ComponentModel.DataAnnotations;

namespace OTP.Entities;

public class Warehouse
{
    [Key]
    public int Id { get; private set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; private set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Address { get; private set; } = string.Empty;

    public static Warehouse CreateEntity(int id, string name, string address)
    {
        return new Warehouse
        {
            Id = id,
            Name = name ?? string.Empty,
            Address = address ?? string.Empty
        };
    }
}
