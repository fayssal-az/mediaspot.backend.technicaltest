using Mediaspot.Domain.Title;
using MediatR;

namespace Mediaspot.Application.Queries.GetTitles;

public sealed record GetTitlesQuery : IRequest<IReadOnlyList<Title>>;