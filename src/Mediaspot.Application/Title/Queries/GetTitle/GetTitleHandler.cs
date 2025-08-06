using Mediaspot.Application.Common;
using Mediaspot.Domain.Title;
using MediatR;

namespace Mediaspot.Application.Queries.GetTitle;

public sealed class GetTitleHandler(ITitleRepository titleRepository) : IRequestHandler<GetTitleQuery, Title?>
{
    public async Task<Title?> Handle(GetTitleQuery request, CancellationToken cancellationToken)
    {
        return await titleRepository.GetByIdAsync(request.Id, cancellationToken);
    }
}