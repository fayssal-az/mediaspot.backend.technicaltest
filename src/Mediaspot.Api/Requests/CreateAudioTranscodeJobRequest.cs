namespace Mediaspot.Api.DTOs;

public record CreateAudioTranscodeJobRequest(
    Guid AssetId,
    Guid MediaFileId,
    string Preset
);
