using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Commands.CreateVideo;

public record CreateVideoTranscodeJobCommand(
    Guid AssetId,
    Guid MediaFileId,
    string Preset
) : IRequest<Guid>;
