using MediatR;

namespace Mediaspot.Application.Assets.Commands.CreateAudio;

public sealed record CreateAudioAssetCommand(
    string ExternalId,
    string Title,
    string? Description,
    string? Language,
    double DurationInSeconds,
    string FilePath,
    long FileSizeInBytes,
    int Bitrate,
    int SampleRate,
    string Channels
) : IRequest<Guid>;
