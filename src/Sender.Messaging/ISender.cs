namespace Sender.Messaging;

/// <summary>
/// Defines a sender for dispatching requests
/// </summary>
public interface ISender
{
    /// <summary>
    /// Sends a request without a response
    /// </summary>
    /// <typeparam name="TRequest">The type of request</typeparam>
    /// <param name="request">The request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task SendAsync<TRequest>(TRequest request, CancellationToken cancellationToken = default) 
        where TRequest : IRequest;

    /// <summary>
    /// Sends a request with a response
    /// </summary>
    /// <typeparam name="TResponse">The type of response</typeparam>
    /// <param name="request">The request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The response</returns>
    Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}

