using OTP.Models.Enums;

namespace OTP.Infrastructure;

public static class EnumNames
{
    private static readonly (MaterialProperties Flag, string Name)[] PropertyNames =
    {
        (MaterialProperties.Fragile, "Хрупкое"),
        (MaterialProperties.Hazardous, "Опасное"),
        (MaterialProperties.Perishable, "Скоропортящееся"),
        (MaterialProperties.ColdStorage, "Холодное хранение")
    };

    public static string Get(UnitOfMeasure unit) => unit switch
    {
        UnitOfMeasure.Piece => "шт.",
        UnitOfMeasure.Kilogram => "кг",
        UnitOfMeasure.Meter => "м",
        UnitOfMeasure.Liter => "л",
        _ => unit.ToString()
    };

    public static string Get(MovementType type) => type switch
    {
        MovementType.Receipt => "Поступление на склад",
        MovementType.IssueToProduction => "Передача в производство",
        MovementType.DefectReturn => "Возврат брака на склад",
        _ => type.ToString()
    };

    public static string Get(RequestStatus status) => status switch
    {
        RequestStatus.Open => "Открыта",
        RequestStatus.Fulfilled => "Выполнена",
        _ => status.ToString()
    };

    public static string Get(MaterialProperties properties)
        => properties == MaterialProperties.None
            ? "—"
            : string.Join(", ", PropertyNames.Where(p => properties.HasFlag(p.Flag)).Select(p => p.Name));
}
