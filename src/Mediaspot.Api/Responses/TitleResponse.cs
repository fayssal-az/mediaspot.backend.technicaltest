namespace Mediaspot.Api.Responses;

public sealed record TitleResponse(
    Guid Id,
    string Name,
    string? Description,
    DateTime ReleaseDate,
    string Type
);