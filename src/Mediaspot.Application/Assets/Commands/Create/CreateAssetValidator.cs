using FluentValidation;

namespace Mediaspot.Application.Assets.Commands.Create;

public sealed class CreateAssetValidator : AbstractValidator<CreateAssetCommand>
{
    public CreateAssetValidator()
    {
        RuleFor(x => x.ExternalId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty();
        RuleFor(x => x.AssetType).NotEmpty().Must(BeValidAssetType)
            .WithMessage("AssetType must be either 'Audio' or 'Video'");
        RuleFor(x => x.DurationInSeconds).GreaterThan(0);

        // Video-specific validation
        When(x => x.AssetType.ToLowerInvariant() == "video", () =>
        {
            RuleFor(x => x.Resolution).NotEmpty().WithMessage("Resolution is required for video assets");
            RuleFor(x => x.FrameRate).GreaterThan(0).WithMessage("FrameRate must be positive for video assets");
            RuleFor(x => x.VideoCodec).NotEmpty().WithMessage("VideoCodec is required for video assets");
        });

        // Audio-specific validation
        When(x => x.AssetType.ToLowerInvariant() == "audio", () =>
        {
            RuleFor(x => x.Bitrate).GreaterThan(0).WithMessage("Bitrate must be positive for audio assets");
            RuleFor(x => x.SampleRate).GreaterThan(0).WithMessage("SampleRate must be positive for audio assets");
            RuleFor(x => x.Channels).NotEmpty().WithMessage("Channels is required for audio assets");
        });
    }

    private static bool BeValidAssetType(string assetType)
    {
        return assetType?.ToLowerInvariant() is "audio" or "video";
    }
}
