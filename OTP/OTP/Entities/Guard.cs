namespace OTP.Entities;

internal static class Guard
{
    public static string NotBlank(string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"Поле «{field}» не заполнено.");
        }

        return value.Trim();
    }

    public static decimal Positive(decimal value, string field)
    {
        if (value <= 0)
        {
            throw new ArgumentException($"Значение поля «{field}» должно быть больше нуля.");
        }

        return value;
    }

    public static decimal NotNegative(decimal value, string field)
    {
        if (value < 0)
        {
            throw new ArgumentException($"Значение поля «{field}» не может быть отрицательным.");
        }

        return value;
    }

    public static int Selected(int id, string field)
    {
        if (id <= 0)
        {
            throw new ArgumentException($"Не выбрано значение поля «{field}».");
        }

        return id;
    }

    public static T NotNull<T>(T? value, string paramName) where T : class
        => value ?? throw new ArgumentNullException(paramName);
}
