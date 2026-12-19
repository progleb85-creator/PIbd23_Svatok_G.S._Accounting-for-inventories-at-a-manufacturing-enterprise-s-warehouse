namespace OTP.Infrastructure;

public sealed class ListItem<T>
{
    public ListItem(T value, string text)
    {
        Value = value;
        Text = text;
    }

    public T Value { get; }

    public string Text { get; }

    public override string ToString() => Text;
}
