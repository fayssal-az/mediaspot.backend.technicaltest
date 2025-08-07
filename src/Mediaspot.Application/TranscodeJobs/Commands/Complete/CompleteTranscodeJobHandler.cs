using Mediaspot.Application.Common;
using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Commands.Complete;

public sealed class CompleteTranscodeJobHandler(
    ITranscodeJobRepository transcodeJobRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<CompleteTranscodeJobCommand>
{
    public async Task Handle(CompleteTranscodeJobCommand request, CancellationToken cancellationToken)
    {
        var transcodeJob = await transcodeJobRepository.GetByIdAsync(request.TranscodeJobId, cancellationToken);
        if (transcodeJob is null)
            throw new KeyNotFoundException($"Transcode job with ID {request.TranscodeJobId} was not found");

        transcodeJob.CompleteTranscoding();
        transcodeJobRepository.Update(transcodeJob);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
