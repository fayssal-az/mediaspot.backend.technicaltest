using Mediaspot.Domain.Assets.ValueObjects;

namespace Mediaspot.Api.DTOs;

public record CreateVideoTranscodeJobRequest(
    Guid AssetId,
    Guid MediaFileId,
    string Preset
);
