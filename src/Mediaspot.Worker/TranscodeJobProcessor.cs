using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Mediaspot.Worker;

public class TranscodeJobProcessor
{
    private readonly ILogger<TranscodeJobProcessor> _logger;

    public TranscodeJobProcessor(ILogger<TranscodeJobProcessor> logger)
    {
        _logger = logger;
    }

    [Function("ProcessTranscodeJob")]
    public async Task ProcessTranscodeJobFromQueue(
        [ServiceBusTrigger("transcode-jobs", Connection = "ServiceBusConnection")]
        string transcodeJobMessage)
    {
        _logger.LogInformation("Received transcode job for processing: {TranscodeJobMessage}", transcodeJobMessage);

        try
        {
            var transcodeJobData = JsonSerializer.Deserialize<TranscodeJobData>(transcodeJobMessage);

            if (transcodeJobData is null)
            {
                _logger.LogError("Failed to deserialize transcode job message: {TranscodeJobMessage}", transcodeJobMessage);
                return;
            }

            _logger.LogInformation("Starting transcode processing for job {TranscodeJobId} on asset {AssetId} with preset {PresetName}",
                transcodeJobData.TranscodeJobId, transcodeJobData.AssetId, transcodeJobData.PresetName);

            // Simulate transcode processing with 10 second delay
            await Task.Delay(TimeSpan.FromSeconds(10));

            // Update transcode job status to succeeded
            await UpdateTranscodeJobStatusToSucceeded(transcodeJobData.TranscodeJobId);

            _logger.LogInformation("Transcode job {TranscodeJobId} completed successfully", transcodeJobData.TranscodeJobId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process transcode job: {TranscodeJobMessage}", transcodeJobMessage);
            throw;
        }
    }

    private async Task UpdateTranscodeJobStatusToSucceeded(Guid transcodeJobId)
    {
        // TODO: In a real implementation, this would call the API or database to update the job status
        // For now, just simulate the update with a log
        _logger.LogInformation("Updating transcode job {TranscodeJobId} status from Running to Succeeded", transcodeJobId);

        // Simulate database/API call delay
        await Task.Delay(100);

        _logger.LogInformation("Transcode job {TranscodeJobId} status successfully updated to Succeeded", transcodeJobId);
    }
}

public record TranscodeJobData(
    Guid TranscodeJobId,
    Guid AssetId,
    string PresetName,
    string MediaFileName,
    string SourceFormat,
    string TargetFormat
);
