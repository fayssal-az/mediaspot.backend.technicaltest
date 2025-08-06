using MediatR;

namespace Mediaspot.Application.Commands.UpdateTitle;

public sealed record UpdateTitleCommand(
    Guid Id,
    string Name,
    string? Description,
    DateTime ReleaseDate,
    string Type
) : IRequest;