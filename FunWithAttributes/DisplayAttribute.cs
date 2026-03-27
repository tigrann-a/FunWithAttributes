namespace FunWithAttributes;

[AttributeUsage(AttributeTargets.Property)]
internal class DisplayAttribute(string label, ConsoleColor color = ConsoleColor.White) : Attribute
{
    public string Label { get; } = label ??
        throw new ArgumentNullException(nameof(label));

    public ConsoleColor Color { get; } = color;
}
