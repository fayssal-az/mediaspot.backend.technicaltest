using Mediaspot.Domain.Transcoding;
using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Queries.GetPendingJobs;

public sealed record GetPendingTranscodeJobsQuery() : IRequest<IEnumerable<TranscodeJob>>;
