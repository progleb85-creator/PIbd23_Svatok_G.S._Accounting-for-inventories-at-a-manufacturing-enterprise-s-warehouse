namespace OTP.Entities.Enums;

[Flags]
public enum MaterialProperties
{
    None = 0,
    Fragile = 1,
    Hazardous = 2,
    Perishable = 4,
    ColdStorage = 8
}
