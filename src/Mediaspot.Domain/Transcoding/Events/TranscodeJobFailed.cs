using Mediaspot.Domain.Common;

namespace Mediaspot.Domain.Transcoding.Events;

public sealed record TranscodeJobFailed(Guid JobId, Guid AssetId, DateTime FailedAt) : IDomainEvent
{
    public DateTime OccurredOnUtc => throw new NotImplementedException();
}
