using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Commands.Create;

public sealed record CreateTranscodeJobCommand(Guid AssetId, Guid MediaFileId, string Preset) : IRequest<Guid>;
