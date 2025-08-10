using MediatR;

namespace Mediaspot.Application.Assets.Commands.Create;

public sealed record CreateAssetCommand(
    string ExternalId,
    string Title,
    string? Description,
    string? Language,
    string AssetType, // "Audio" or "Video"
    int DurationInSeconds,
    // Video-specific properties
    string? Resolution = null,
    decimal? FrameRate = null,
    string? VideoCodec = null,
    // Audio-specific properties
    int? Bitrate = null,
    int? SampleRate = null,
    string? Channels = null
) : IRequest<Guid>;
