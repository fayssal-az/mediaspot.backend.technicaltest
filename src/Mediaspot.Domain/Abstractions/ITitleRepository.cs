using Mediaspot.Domain.Title;
namespace Mediaspot.Application.Common;

public interface ITitleRepository
{
    Task<Title?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Title?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Title>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Title title, CancellationToken cancellationToken = default);
    void Update(Title title);
}