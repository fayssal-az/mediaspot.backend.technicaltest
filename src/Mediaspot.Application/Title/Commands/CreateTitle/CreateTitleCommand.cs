using MediatR;

namespace Mediaspot.Application.Commands.CreateTitle;

public sealed record CreateTitleCommand(
    string Name,
    string? Description,
    DateTime ReleaseDate,
    string Type
) : IRequest<Guid>;