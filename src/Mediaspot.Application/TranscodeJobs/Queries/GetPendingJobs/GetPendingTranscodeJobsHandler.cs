using Mediaspot.Application.Common;
using Mediaspot.Domain.Transcoding;
using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Queries.GetPendingJobs;

public sealed class GetPendingTranscodeJobsHandler(ITranscodeJobRepository transcodeJobRepository)
    : IRequestHandler<GetPendingTranscodeJobsQuery, IEnumerable<TranscodeJob>>
{
    public async Task<IEnumerable<TranscodeJob>> Handle(GetPendingTranscodeJobsQuery request, CancellationToken cancellationToken)
    {
        return await transcodeJobRepository.GetPendingJobsAsync(cancellationToken);
    }
}
