using Microsoft.Extensions.DependencyInjection;
using Sender.Core.Exceptions;
using Sender.Messaging;

namespace Sender.Core;

/// <summary>
/// Default implementation of ISender
/// </summary>
internal sealed class Sender : ISender
{
    private readonly IServiceProvider _serviceProvider;

    public Sender(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    public async Task SendAsync<TRequest>(TRequest request, CancellationToken cancellationToken = default) 
        where TRequest : IRequest
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        var handler = _serviceProvider.GetService<IRequestHandler<TRequest>>();
        
        if (handler == null)
            throw new HandlerNotFoundException(typeof(TRequest));

        await handler.HandleAsync(request, cancellationToken);
    }

    public async Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        var requestType = request.GetType();
        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, typeof(TResponse));
        
        var handler = _serviceProvider.GetService(handlerType);
        
        if (handler == null)
            throw new HandlerNotFoundException(requestType);

        var method = handlerType.GetMethod(nameof(IRequestHandler<IRequest<TResponse>, TResponse>.HandleAsync));
        
        if (method == null)
            throw new InvalidOperationException($"HandleAsync method not found on handler for {requestType.Name}");

        var task = method.Invoke(handler, new object[] { request, cancellationToken }) as Task<TResponse>;
        
        if (task == null)
            throw new InvalidOperationException($"Handler for {requestType.Name} did not return a Task<{typeof(TResponse).Name}>");

        return await task;
    }
}

