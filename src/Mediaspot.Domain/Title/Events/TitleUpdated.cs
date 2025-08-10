using Mediaspot.Domain.Common;

namespace Mediaspot.Domain.Events;

public sealed record TitleUpdated(Guid TitleId) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
