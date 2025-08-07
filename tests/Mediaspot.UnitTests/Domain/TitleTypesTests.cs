using Mediaspot.Domain.ValueObjects;
using Shouldly;

namespace Mediaspot.UnitTests.Domain;

public sealed class TitleTypeTests
{
    [Theory]
    [InlineData("Movie")]
    [InlineData("Series")]
    [InlineData("Documentary")]
    [InlineData("ShortFilm")]
    public void FromString_Should_Create_Valid_TitleType(string validType)
    {
        // Act
        var titleType = TitleType.FromString(validType);

        // Assert
        titleType.Value.ShouldBe(validType);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void FromString_Should_Throw_When_Value_Is_NullOrEmpty(string invalidValue)
    {
        // Act & Assert
        Should.Throw<ArgumentException>(() => TitleType.FromString(invalidValue))
            .Message.ShouldContain("Title type cannot be null or empty");
    }

    [Theory]
    [InlineData("InvalidType")]
    [InlineData("movie")]
    [InlineData("MOVIE")]
    [InlineData("Film")]
    public void FromString_Should_Throw_When_Type_Is_Invalid(string invalidType)
    {
        // Act & Assert
        var exception = Should.Throw<ArgumentException>(() => TitleType.FromString(invalidType));
        exception.Message.ShouldContain($"Invalid title type: {invalidType}");
        exception.Message.ShouldContain("Valid types are:");
    }

    [Fact]
    public void ImplicitConversion_Should_Convert_To_String()
    {
        // Arrange
        var titleType = TitleType.Movie;

        // Act
        string stringValue = titleType;

        // Assert
        stringValue.ShouldBe("Movie");
    }

    [Fact]
    public void ToString_Should_Return_Value()
    {
        // Arrange
        var titleType = TitleType.Series;

        // Act
        var result = titleType.ToString();

        // Assert
        result.ShouldBe("Series");
    }

    [Fact]
    public void PredefinedTypes_Should_Have_Correct_Values()
    {
        // Assert
        TitleType.Movie.Value.ShouldBe("Movie");
        TitleType.Series.Value.ShouldBe("Series");
        TitleType.Documentary.Value.ShouldBe("Documentary");
        TitleType.ShortFilm.Value.ShouldBe("ShortFilm");
    }
}