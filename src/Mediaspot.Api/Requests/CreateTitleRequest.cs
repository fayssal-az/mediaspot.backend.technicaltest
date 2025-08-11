namespace Mediaspot.Api.DTOs;

public sealed record CreateTitleRequest(
    string Name,
    string? Description,
    DateTime ReleaseDate,
    string Type
);