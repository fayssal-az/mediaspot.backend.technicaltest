using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Commands.CreateAudio;

public record CreateAudioTranscodeJobCommand(
    Guid AssetId,
    Guid MediaFileId,
    string Preset
) : IRequest<Guid>;
