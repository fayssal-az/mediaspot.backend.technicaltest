using Mediaspot.Application.Common;
using Mediaspot.Domain.Transcoding;
using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Queries.GetById;

public sealed class GetTranscodeJobByIdHandler(ITranscodeJobRepository transcodeJobRepository)
    : IRequestHandler<GetTranscodeJobByIdQuery, TranscodeJob?>
{
    public async Task<TranscodeJob?> Handle(GetTranscodeJobByIdQuery request, CancellationToken cancellationToken)
    {
        return await transcodeJobRepository.GetByIdAsync(request.TranscodeJobId, cancellationToken);
    }
}
