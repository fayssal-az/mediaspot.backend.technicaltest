using FluentValidation;

namespace Mediaspot.Application.Assets.Commands.CreateVideo;

public sealed class CreateVideoAssetValidator : AbstractValidator<CreateVideoAssetCommand>
{
    public CreateVideoAssetValidator()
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

        RuleFor(x => x.VideoCodec)
            .NotEmpty()
            .WithMessage("Video codec is required.");

        RuleFor(x => x.Resolution)
            .NotEmpty()
            .WithMessage("Resolution is required.");

        RuleFor(x => x.FrameRate)
            .GreaterThan(0)
            .WithMessage("Frame rate must be greater than 0.");
    }
}
