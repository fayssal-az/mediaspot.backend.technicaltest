using Mediaspot.Domain.Title;
using MediatR;

namespace Mediaspot.Application.Queries.GetTitle;

public sealed record GetTitleQuery(Guid Id) : IRequest<Title?>;