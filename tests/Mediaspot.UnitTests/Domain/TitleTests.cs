using Mediaspot.Domain.Title;
using Mediaspot.Domain.Events;
using Mediaspot.Domain.ValueObjects;
using Shouldly;

namespace Mediaspot.UnitTests.Domain;

public sealed class TitleTests
{
    [Fact]
    public void Constructor_Should_Create_Title_With_Valid_Properties()
    {
        // Arrange
        var name = "Inception";
        var description = "A mind-bending thriller";
        var releaseDate = new DateTime(2010, 7, 16);
        var type = TitleType.Movie;

        // Act
        var title = new Title(name, description, releaseDate, type);

        // Assert
        title.Id.ShouldNotBe(Guid.Empty);
        title.Name.ShouldBe(name);
        title.Description.ShouldBe(description);
        title.ReleaseDate.ShouldBe(releaseDate);
        title.Type.ShouldBe(type);
    }

    [Fact]
    public void Constructor_Should_Raise_TitleCreated_Event()
    {
        // Arrange
        var name = "The Matrix";
        var description = "A sci-fi classic";
        var releaseDate = new DateTime(1999, 3, 31);
        var type = TitleType.Movie;

        // Act
        var title = new Title(name, description, releaseDate, type);

        // Assert
        var domainEvent = title.DomainEvents.OfType<TitleCreated>().FirstOrDefault();
        domainEvent.ShouldNotBeNull();
        domainEvent.TitleId.ShouldBe(title.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_Should_Throw_When_Name_Is_Invalid(string invalidName)
    {
        // Arrange
        var description = "A great movie";
        var releaseDate = DateTime.UtcNow;
        var type = TitleType.Movie;

        // Act & Assert
        Should.Throw<ArgumentException>(() => new Title(invalidName, description, releaseDate, type))
            .Message.ShouldContain("Title name cannot be null or empty");
    }

    [Fact]
    public void Constructor_Should_Throw_When_Name_Exceeds_MaxLength()
    {
        // Arrange
        var longName = new string('A', 201);
        var description = "A great movie";
        var releaseDate = DateTime.UtcNow;
        var type = TitleType.Movie;

        // Act & Assert
        Should.Throw<ArgumentException>(() => new Title(longName, description, releaseDate, type))
            .Message.ShouldContain("Title name cannot exceed 200 characters");
    }

    [Fact]
    public void Constructor_Should_Throw_When_ReleaseDate_Is_Too_Far_In_Future()
    {
        // Arrange
        var name = "Future Movie";
        var description = "A movie from the distant future";
        var releaseDate = DateTime.UtcNow.AddYears(11);
        var type = TitleType.Movie;

        // Act & Assert
        Should.Throw<ArgumentException>(() => new Title(name, description, releaseDate, type))
            .Message.ShouldContain("Release date cannot be more than 10 years in the future");
    }

    [Fact]
    public void UpdateDetails_Should_Update_Properties_When_Valid()
    {
        // Arrange
        var title = new Title("Original Name", "Original Description", DateTime.UtcNow, TitleType.Movie);
        title.ClearDomainEvents(); // Clear creation event

        var newName = "Updated Name";
        var newDescription = "Updated Description";
        var newReleaseDate = new DateTime(2025, 1, 1);
        var newType = TitleType.Series;

        // Act
        title.UpdateDetails(newName, newDescription, newReleaseDate, newType);

        // Assert
        title.Name.ShouldBe(newName);
        title.Description.ShouldBe(newDescription);
        title.ReleaseDate.ShouldBe(newReleaseDate);
        title.Type.ShouldBe(newType);
    }

    [Fact]
    public void UpdateDetails_Should_Raise_TitleUpdated_Event_When_Changes_Made()
    {
        // Arrange
        var title = new Title("Original Name", "Original Description", DateTime.UtcNow, TitleType.Movie);
        title.ClearDomainEvents();

        // Act
        title.UpdateDetails("New Name", "New Description", DateTime.UtcNow, TitleType.Series);

        // Assert
        var domainEvent = title.DomainEvents.OfType<TitleUpdated>().FirstOrDefault();
        domainEvent.ShouldNotBeNull();
        domainEvent.TitleId.ShouldBe(title.Id);
    }

    [Fact]
    public void UpdateDetails_Should_Not_Raise_Event_When_No_Changes_Made()
    {
        // Arrange
        var name = "Same Name";
        var description = "Same Description";
        var releaseDate = DateTime.UtcNow;
        var type = TitleType.Movie;

        var title = new Title(name, description, releaseDate, type);
        title.ClearDomainEvents();

        // Act
        title.UpdateDetails(name, description, releaseDate, type);

        // Assert
        title.DomainEvents.ShouldBeEmpty();
    }
}