namespace Sender.Messaging;

/// <summary>
/// Represents a request without a response
/// </summary>
public interface IRequest
{
}

/// <summary>
/// Represents a request with a response
/// </summary>
/// <typeparam name="TResponse">The response type</typeparam>
public interface IRequest<out TResponse>
{
}

