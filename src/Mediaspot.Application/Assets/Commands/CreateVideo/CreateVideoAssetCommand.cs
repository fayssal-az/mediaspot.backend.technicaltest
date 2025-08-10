using MediatR;

namespace Mediaspot.Application.Assets.Commands.CreateVideo;

public sealed record CreateVideoAssetCommand(
    string ExternalId,
    string Title,
    string? Description,
    string? Language,
    double DurationInSeconds,
    string FilePath,
    long FileSizeInBytes,
    string VideoCodec,
    string Resolution,
    double FrameRate
) : IRequest<Guid>;
