namespace Mediaspot.Api.DTOs;

public sealed record UpdateMetadataRequest(string Title, string? Description, string? Language);
