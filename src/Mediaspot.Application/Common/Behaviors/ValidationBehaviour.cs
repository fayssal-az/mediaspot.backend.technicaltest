using FluentValidation;
using MediatR;

namespace Mediaspot.Application.Common.Behaviors;

public sealed class ValidationBehaviour<TAssetRequest, TAssetResponse> : IPipelineBehavior<TAssetRequest, TAssetResponse>
    where TAssetRequest : IRequest<TAssetResponse>
{
    private readonly IEnumerable<IValidator<TAssetRequest>> _assetValidators;

    public ValidationBehaviour(IEnumerable<IValidator<TAssetRequest>> assetValidators)
    {
        _assetValidators = assetValidators;
    }

    public async Task<TAssetResponse> Handle(TAssetRequest assetRequest, RequestHandlerDelegate<TAssetResponse> nextAssetHandler, CancellationToken assetCancellationToken)
    {
        if (!_assetValidators.Any())
            return await nextAssetHandler();

        var assetValidationContext = new ValidationContext<TAssetRequest>(assetRequest);

        var assetValidationResults = await Task.WhenAll(
            _assetValidators.Select(assetValidator =>
                assetValidator.ValidateAsync(assetValidationContext, assetCancellationToken)));

        var assetValidationFailures = assetValidationResults
            .SelectMany(assetValidationResult => assetValidationResult.Errors)
            .Where(assetValidationFailure => assetValidationFailure != null)
            .ToList();

        if (assetValidationFailures.Count != 0)
            throw new ValidationException(assetValidationFailures);

        return await nextAssetHandler();
    }
}