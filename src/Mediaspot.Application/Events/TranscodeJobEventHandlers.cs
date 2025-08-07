using Mediaspot.Domain.Transcoding.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Mediaspot.Application.Events;

public sealed class TranscodeJobStartedHandler(ILogger<TranscodeJobStartedHandler> logger)
    : INotificationHandler<TranscodeJobStarted>
{
    public Task Handle(TranscodeJobStarted notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Transcode job {JobId} for asset {AssetId} started at {StartedAt}",
            notification.JobId, notification.AssetId, notification.StartedAt);
        return Task.CompletedTask;
    }
}

public sealed class TranscodeJobCompletedHandler(ILogger<TranscodeJobCompletedHandler> logger)
    : INotificationHandler<TranscodeJobCompleted>
{
    public Task Handle(TranscodeJobCompleted notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Transcode job {JobId} for asset {AssetId} completed at {CompletedAt}",
            notification.JobId, notification.AssetId, notification.CompletedAt);
        return Task.CompletedTask;
    }
}

public sealed class TranscodeJobFailedHandler(ILogger<TranscodeJobFailedHandler> logger)
    : INotificationHandler<TranscodeJobFailed>
{
    public Task Handle(TranscodeJobFailed notification, CancellationToken cancellationToken)
    {
        logger.LogWarning("Transcode job {JobId} for asset {AssetId} failed at {FailedAt}",
            notification.JobId, notification.AssetId, notification.FailedAt);
        return Task.CompletedTask;
    }
}
