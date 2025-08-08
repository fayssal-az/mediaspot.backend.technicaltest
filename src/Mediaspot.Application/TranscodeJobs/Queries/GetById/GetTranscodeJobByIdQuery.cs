using Mediaspot.Domain.Transcoding;
using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Queries.GetById;

public sealed record GetTranscodeJobByIdQuery(Guid TranscodeJobId) : IRequest<TranscodeJob?>;
