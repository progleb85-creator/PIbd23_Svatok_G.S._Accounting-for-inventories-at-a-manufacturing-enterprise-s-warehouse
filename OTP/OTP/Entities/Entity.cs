using System.ComponentModel.DataAnnotations;

namespace OTP.Entities;

public abstract class Entity
{
    [Key]
    public int Id { get; private set; }
}
