using Mediaspot.Domain.Common;
using Mediaspot.Domain.Events;
using Mediaspot.Domain.ValueObjects;

namespace Mediaspot.Domain.Title;

public sealed class Title : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTime ReleaseDate { get; private set; }
    public TitleType Type { get; private set; } = TitleType.Movie;

    // EF Core constructor
    private Title() { }

    public Title(string name, string? description, DateTime releaseDate, TitleType type)
    {
        ValidateName(name);
        ValidateReleaseDate(releaseDate);

        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        ReleaseDate = releaseDate;
        Type = type;

        Raise(new TitleCreated(Id));
    }

    public void UpdateDetails(string name, string? description, DateTime releaseDate, TitleType type)
    {
        ValidateName(name);
        ValidateReleaseDate(releaseDate);

        var hasChanges = Name != name || Description != description ||
                        ReleaseDate != releaseDate || Type.Value != type.Value;

        if (!hasChanges) return;

        Name = name;
        Description = description;
        ReleaseDate = releaseDate;
        Type = type;

        Raise(new TitleUpdated(Id));
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Title name cannot be null or empty.", nameof(name));

        if (name.Length > 200)
            throw new ArgumentException("Title name cannot exceed 200 characters.", nameof(name));
    }

    private static void ValidateReleaseDate(DateTime releaseDate)
    {
        if (releaseDate > DateTime.UtcNow.AddYears(10))
            throw new ArgumentException("Release date cannot be more than 10 years in the future.", nameof(releaseDate));
    }
}