namespace Mediaspot.Domain.ValueObjects;

public sealed record TitleType
{
    public static readonly TitleType Movie = new("Movie");
    public static readonly TitleType Series = new("Series");
    public static readonly TitleType Documentary = new("Documentary");
    public static readonly TitleType ShortFilm = new("ShortFilm");

    private static readonly HashSet<string> ValidTypes = new()
    {
        Movie.Value, Series.Value, Documentary.Value, ShortFilm.Value
    };

    public string Value { get; }

    private TitleType(string value)
    {
        Value = value;
    }

    public static TitleType FromString(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Title type cannot be null or empty.", nameof(value));

        if (!ValidTypes.Contains(value))
            throw new ArgumentException($"Invalid title type: {value}. Valid types are: {string.Join(", ", ValidTypes)}", nameof(value));

        return new TitleType(value);
    }

    public static implicit operator string(TitleType titleType) => titleType.Value;
    public override string ToString() => Value;
}