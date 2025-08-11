namespace Mediaspot.Api.DTOs;

public sealed record UpdateTitleRequest(
    string Name,
    string? Description,
    DateTime ReleaseDate,
    string Type
);