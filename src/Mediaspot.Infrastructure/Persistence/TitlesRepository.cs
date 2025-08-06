using Mediaspot.Application.Common;
using Mediaspot.Domain.Title;
using Microsoft.EntityFrameworkCore;

namespace Mediaspot.Infrastructure.Persistence;

public sealed class TitleRepository(MediaspotDbContext context) : ITitleRepository
{
    public async Task<Title?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Titles.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<Title?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await context.Titles.FirstOrDefaultAsync(t => t.Name == name, cancellationToken);
    }

    public async Task<IReadOnlyList<Title>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.Titles.OrderBy(t => t.Name).ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Title title, CancellationToken cancellationToken = default)
    {
        await context.Titles.AddAsync(title, cancellationToken);
    }

    public void Update(Title title)
    {
        context.Titles.Update(title);
    }
}