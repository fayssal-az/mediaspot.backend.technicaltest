using Mediaspot.Domain.Common;

namespace Mediaspot.Domain.Transcoding.Events;

public sealed record TranscodeJobCompleted(Guid JobId, Guid AssetId, DateTime CompletedAt) : IDomainEvent{
    public DateTime OccurredOnUtc => DateTime.UtcNow;
}
