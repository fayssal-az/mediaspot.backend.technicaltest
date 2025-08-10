using FluentValidation;
using Mediaspot.Application.Common.Behaviors;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Mediaspot.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection mediaSpotServices)
    {
        var mediaSpotApplicationAssembly = Assembly.GetExecutingAssembly();

        // Register MediatR handlers
        mediaSpotServices.AddMediatR(config =>
            config.RegisterServicesFromAssembly(mediaSpotApplicationAssembly));

        // Register FluentValidation validators
        mediaSpotServices.AddValidatorsFromAssembly(mediaSpotApplicationAssembly);

        // Register validation pipeline behavior
        mediaSpotServices.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));

        return mediaSpotServices;
    }
}