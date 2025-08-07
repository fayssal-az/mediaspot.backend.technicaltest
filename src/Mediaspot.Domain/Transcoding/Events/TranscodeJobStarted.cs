using Mediaspot.Domain.Common;

namespace Mediaspot.Domain.Transcoding.Events;

public sealed record TranscodeJobStarted(Guid JobId, Guid AssetId, DateTime StartedAt) : IDomainEvent
{
    public DateTime OccurredOnUtc => DateTime.UtcNow;
}
