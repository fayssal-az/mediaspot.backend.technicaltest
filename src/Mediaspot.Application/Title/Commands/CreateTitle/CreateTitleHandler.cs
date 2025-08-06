using Mediaspot.Application.Common;
using Mediaspot.Domain.Title;
using Mediaspot.Domain.ValueObjects;
using MediatR;

namespace Mediaspot.Application.Commands.CreateTitle;

public sealed class CreateTitleHandler(
    ITitleRepository titleRepository,
    IUnitOfWork unitOfWork
) : IRequestHandler<CreateTitleCommand, Guid>
{
    public async Task<Guid> Handle(CreateTitleCommand request, CancellationToken cancellationToken)
    {
        // Check for unique name constraint
        var existingTitle = await titleRepository.GetByNameAsync(request.Name, cancellationToken);
        if (existingTitle is not null)
        {
            throw new InvalidOperationException($"A title with the name '{request.Name}' already exists.");
        }

        var titleType = TitleType.FromString(request.Type);
        var title = new Title(request.Name, request.Description, request.ReleaseDate, titleType);

        await titleRepository.AddAsync(title, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return title.Id;
    }
}