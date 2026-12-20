namespace OTP.Infrastructure;

public static class ListItems
{
    public static List<ListItem<T>> FromEnum<T>(Func<T, string> nameSelector) where T : struct, Enum
        => Enum.GetValues<T>().Select(value => new ListItem<T>(value, nameSelector(value))).ToList();
}
