using Mediaspot.Application.Common;
using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Commands.Fail;

public sealed class FailTranscodeJobHandler(
    ITranscodeJobRepository transcodeJobRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<FailTranscodeJobCommand>
{
    public async Task Handle(FailTranscodeJobCommand request, CancellationToken cancellationToken)
    {
        var transcodeJob = await transcodeJobRepository.GetByIdAsync(request.TranscodeJobId, cancellationToken);
        if (transcodeJob is null)
            throw new KeyNotFoundException($"Transcode job with ID {request.TranscodeJobId} was not found");

        transcodeJob.FailTranscoding();
        transcodeJobRepository.Update(transcodeJob);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
