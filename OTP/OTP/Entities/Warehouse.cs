using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OTP.Entities;

[Index(nameof(Name), IsUnique = true)]
public sealed class Warehouse : Entity
{
    private Warehouse()
    {
    }

    [Required]
    [MaxLength(200)]
    public string Name { get; private set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Address { get; private set; } = string.Empty;

    public static Warehouse Create(string name, string address)
    {
        var warehouse = new Warehouse();
        warehouse.Update(name, address);
        return warehouse;
    }

    public void Update(string name, string address)
    {
        var validName = Guard.NotBlank(name, "Название");
        var validAddress = Guard.NotBlank(address, "Адрес");

        Name = validName;
        Address = validAddress;
    }
}
