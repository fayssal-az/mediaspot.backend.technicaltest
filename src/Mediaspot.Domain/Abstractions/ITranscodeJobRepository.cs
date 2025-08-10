using Mediaspot.Domain.Transcoding;

namespace Mediaspot.Application.Common;

public interface ITranscodeJobRepository
{
    Task<TranscodeJob?> GetByIdAsync(Guid transcodeJobId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TranscodeJob>> GetPendingJobsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<TranscodeJob>> GetByAssetIdAsync(Guid assetId, CancellationToken cancellationToken = default);
    Task AddAsync(TranscodeJob transcodeJob, CancellationToken cancellationToken = default);
    void Update(TranscodeJob transcodeJob);
    Task<bool> HasActiveJobsAsync(Guid assetId, CancellationToken ct);
};
