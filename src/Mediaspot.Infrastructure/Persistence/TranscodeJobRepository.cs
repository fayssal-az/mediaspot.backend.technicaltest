using Mediaspot.Application.Common;
using Mediaspot.Domain.Transcoding;
using Microsoft.EntityFrameworkCore;

namespace Mediaspot.Infrastructure.Persistence;

public sealed class TranscodeJobRepository(MediaspotDbContext context) : ITranscodeJobRepository
{
    public async Task<TranscodeJob?> GetByIdAsync(Guid transcodeJobId, CancellationToken cancellationToken = default)
    {
        return await context.TranscodeJobs.FirstOrDefaultAsync(tj => tj.Id == transcodeJobId, cancellationToken);
    }

    public async Task<IEnumerable<TranscodeJob>> GetPendingJobsAsync(CancellationToken cancellationToken = default)
    {
        return await context.TranscodeJobs
            .Where(tj => tj.Status == TranscodeStatus.Pending)
            .OrderBy(tj => tj.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TranscodeJob>> GetByAssetIdAsync(Guid assetId, CancellationToken cancellationToken = default)
    {
        return await context.TranscodeJobs
            .Where(tj => tj.AssetId == assetId)
            .OrderBy(tj => tj.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(TranscodeJob transcodeJob, CancellationToken cancellationToken = default)
    {
        await context.TranscodeJobs.AddAsync(transcodeJob, cancellationToken);
    }

    public void Update(TranscodeJob transcodeJob)
    {
        context.TranscodeJobs.Update(transcodeJob);
    }
    public Task<bool> HasActiveJobsAsync(Guid assetId, CancellationToken ct)
        => context.TranscodeJobs.AnyAsync(j => j.AssetId == assetId && (j.Status == TranscodeStatus.Pending || j.Status == TranscodeStatus.Running), ct);
}
