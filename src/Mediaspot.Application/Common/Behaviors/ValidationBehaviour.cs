using FluentValidation;
using MediatR;

namespace Mediaspot.Application.Common.Behaviors;

public sealed class ValidationBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehaviour(IEnumerable<IValidator<TRequest>> assetValidators)
    {
        _validators = assetValidators;
    }

    public async Task<TResponse> Handle(TRequest assetRequest, RequestHandlerDelegate<TResponse> nextAssetHandler, CancellationToken cancellationToken)
    {
        if (!_validators.Any())
            return await nextAssetHandler();

        var validationContext = new ValidationContext<TRequest>(assetRequest);

        var validationResults = await Task.WhenAll(
            _validators.Select(validator =>
                validator.ValidateAsync(validationContext, cancellationToken)));

        var validationFailures = validationResults
            .SelectMany(validationResult => validationResult.Errors)
            .Where(validationFailure => validationFailure != null)
            .ToList();

        if (validationFailures.Count != 0)
            throw new ValidationException(validationFailures);

        return await nextAssetHandler();
    }
}