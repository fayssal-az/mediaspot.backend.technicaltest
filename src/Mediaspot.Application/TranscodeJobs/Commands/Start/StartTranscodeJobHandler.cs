using Mediaspot.Application.Common;
using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Commands.Start;

public sealed class StartTranscodeJobHandler(
    ITranscodeJobRepository transcodeJobRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<StartTranscodeJobCommand>
{
    public async Task Handle(StartTranscodeJobCommand request, CancellationToken cancellationToken)
    {
        var transcodeJob = await transcodeJobRepository.GetByIdAsync(request.TranscodeJobId, cancellationToken);
        if (transcodeJob is null)
            throw new KeyNotFoundException($"Transcode job with ID {request.TranscodeJobId} was not found");

        transcodeJob.StartTranscoding();
        transcodeJobRepository.Update(transcodeJob);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
