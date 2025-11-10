namespace Sender.Core.Exceptions;

/// <summary>
/// Exception thrown when a handler for a request is not found
/// </summary>
public class HandlerNotFoundException : Exception
{
    public HandlerNotFoundException(Type requestType) 
        : base($"Handler for request type '{requestType.Name}' was not found. Please ensure the handler is registered in the DI container.")
    {
        RequestType = requestType;
    }

    public Type RequestType { get; }
}

