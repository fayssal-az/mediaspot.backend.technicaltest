using Mediaspot.Application.Common;
using Mediaspot.Domain.Title;
using MediatR;

namespace Mediaspot.Application.Queries.GetTitles;

public sealed class GetTitlesHandler(ITitleRepository titleRepository) : IRequestHandler<GetTitlesQuery, IReadOnlyList<Title>>
{
    public async Task<IReadOnlyList<Title>> Handle(GetTitlesQuery request, CancellationToken cancellationToken)
    {
        return await titleRepository.GetAllAsync(cancellationToken);
    }
}