using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Sender.Messaging;

namespace Sender.Core.Configuration;

/// <summary>
/// Extension methods for IServiceCollection to register Sender CQRS services
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds Sender CQRS services to the service collection
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <param name="configure">Configuration action</param>
    public static IServiceCollection AddSender(this IServiceCollection services, Action<SenderConfiguration> configure)
    {
        if (services == null)
            throw new ArgumentNullException(nameof(services));
        
        if (configure == null)
            throw new ArgumentNullException(nameof(configure));

        var configuration = new SenderConfiguration();
        configure(configuration);

        // Register the sender
        services.TryAddScoped<ISender, Sender>();

        // Register all handlers from configured assemblies
        var handlerTypes = new List<(Type handlerType, Type requestType, Type? responseType)>();
        
        foreach (var assembly in configuration.Assemblies)
        {
            RegisterHandlersFromAssembly(services, assembly, handlerTypes);
        }

        // Validate handlers if enabled
        if (configuration.ValidateHandlersOnStartup)
        {
            ValidateHandlers(services, configuration.Assemblies, handlerTypes);
        }

        return services;
    }

    private static void RegisterHandlersFromAssembly(
        IServiceCollection services, 
        Assembly assembly,
        List<(Type handlerType, Type requestType, Type? responseType)> handlerTypes)
    {
        var types = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && !t.IsGenericTypeDefinition);

        foreach (var type in types)
        {
            var interfaces = type.GetInterfaces();

            foreach (var @interface in interfaces)
            {
                if (!@interface.IsGenericType)
                    continue;

                var genericTypeDefinition = @interface.GetGenericTypeDefinition();

                // Handler without response: IRequestHandler<TRequest>
                if (genericTypeDefinition == typeof(IRequestHandler<>))
                {
                    var requestType = @interface.GetGenericArguments()[0];
                    services.AddScoped(@interface, type);
                    handlerTypes.Add((type, requestType, null));
                }
                // Handler with response: IRequestHandler<TRequest, TResponse>
                else if (genericTypeDefinition == typeof(IRequestHandler<,>))
                {
                    var args = @interface.GetGenericArguments();
                    var requestType = args[0];
                    var responseType = args[1];
                    services.AddScoped(@interface, type);
                    handlerTypes.Add((type, requestType, responseType));
                }
            }
        }
    }

    private static void ValidateHandlers(
        IServiceCollection services,
        List<Assembly> assemblies,
        List<(Type handlerType, Type requestType, Type? responseType)> handlerTypes)
    {
        var requestTypes = new List<Type>();

        foreach (var assembly in assemblies)
        {
            var types = assembly.GetTypes()
                .Where(t => !t.IsAbstract && !t.IsInterface);

            foreach (var type in types)
            {
                var interfaces = type.GetInterfaces();

                // Check if implements IRequest or IRequest<T>
                if (interfaces.Any(i => i == typeof(IRequest) || 
                    (i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>))))
                {
                    requestTypes.Add(type);
                }
            }
        }

        // Validate each request has a handler
        var missingHandlers = new List<string>();

        foreach (var requestType in requestTypes)
        {
            var hasHandler = handlerTypes.Any(h => h.requestType == requestType);
            
            if (!hasHandler)
            {
                missingHandlers.Add(requestType.Name);
            }
        }

        if (missingHandlers.Any())
        {
            throw new InvalidOperationException(
                $"The following requests do not have registered handlers: {string.Join(", ", missingHandlers)}. " +
                "Please implement and register handlers for all requests, or disable validation using DisableHandlerValidation().");
        }
    }
}

