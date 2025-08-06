namespace Mediaspot.Api.DTOs;

public sealed record TitleResponse(
    Guid Id,
    string Name,
    string? Description,
    DateTime ReleaseDate,
    string Type
);