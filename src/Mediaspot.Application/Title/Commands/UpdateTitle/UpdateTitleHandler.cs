using Mediaspot.Application.Common;
using Mediaspot.Domain.ValueObjects;
using MediatR;

namespace Mediaspot.Application.Commands.UpdateTitle;

public sealed class UpdateTitleHandler(
    ITitleRepository titleRepository,
    IUnitOfWork unitOfWork
) : IRequestHandler<UpdateTitleCommand>
{
    public async Task Handle(UpdateTitleCommand request, CancellationToken cancellationToken)
    {
        var title = await titleRepository.GetByIdAsync(request.Id, cancellationToken);
        if (title is null)
        {
            throw new KeyNotFoundException($"Title with ID {request.Id} was not found.");
        }

        // Check for unique name constraint (excluding current title)
        var existingTitle = await titleRepository.GetByNameAsync(request.Name, cancellationToken);
        if (existingTitle is not null && existingTitle.Id != request.Id)
        {
            throw new InvalidOperationException($"A title with the name '{request.Name}' already exists.");
        }

        var titleType = TitleType.FromString(request.Type);
        title.UpdateDetails(request.Name, request.Description, request.ReleaseDate, titleType);

        titleRepository.Update(title);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}