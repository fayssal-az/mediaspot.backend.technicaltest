using FluentValidation;

namespace Mediaspot.Application.Commands.CreateTitle;

public sealed class CreateTitleValidator : AbstractValidator<CreateTitleCommand>
{
    public CreateTitleValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.ReleaseDate)
            .LessThanOrEqualTo(DateTime.UtcNow.AddYears(10));

        RuleFor(x => x.Type)
            .NotEmpty()
            .Must(BeValidTitleType)
            .WithMessage("Type must be one of: Movie, Series, Documentary, ShortFilm");
    }

    private static bool BeValidTitleType(string type)
    {
        try
        {
            Domain.ValueObjects.TitleType.FromString(type);
            return true;
        }
        catch
        {
            return false;
        }
    }
}