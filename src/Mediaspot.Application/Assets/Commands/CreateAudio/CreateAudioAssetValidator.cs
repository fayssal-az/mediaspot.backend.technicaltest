using FluentValidation;

namespace Mediaspot.Application.Assets.Commands.CreateAudio;

public sealed class CreateAudioAssetValidator : AbstractValidator<CreateAudioAssetCommand>
{
    public CreateAudioAssetValidator()
    {
        RuleFor(x => x.ExternalId)
            .NotEmpty()
            .WithMessage("External ID is required.");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.");

        RuleFor(x => x.DurationInSeconds)
            .GreaterThan(0)
            .WithMessage("Duration must be greater than 0.");

        RuleFor(x => x.FilePath)
            .NotEmpty()
            .WithMessage("File path is required.");

        RuleFor(x => x.FileSizeInBytes)
            .GreaterThan(0)
            .WithMessage("File size must be greater than 0.");

        RuleFor(x => x.Bitrate)
            .GreaterThan(0)
            .WithMessage("Bitrate must be greater than 0.");

        RuleFor(x => x.SampleRate)
            .GreaterThan(0)
            .WithMessage("Sample rate must be greater than 0.");

        RuleFor(x => x.Channels)
            .NotNull()
            .WithMessage("Channels must be greater than 0.");
    }
}
