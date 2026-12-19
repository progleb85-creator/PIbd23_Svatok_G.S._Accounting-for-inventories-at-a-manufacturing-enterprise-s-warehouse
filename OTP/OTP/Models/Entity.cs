using System.ComponentModel.DataAnnotations;

namespace OTP.Models;

public abstract class Entity
{
    [Key]
    public int Id { get; private set; }
}
