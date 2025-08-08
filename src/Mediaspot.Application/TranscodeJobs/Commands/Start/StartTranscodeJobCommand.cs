using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Commands.Start;

public sealed record StartTranscodeJobCommand(Guid TranscodeJobId) : IRequest;
