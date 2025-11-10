using Sender.Messaging;

namespace Sender.Example.API.Commands;

/// <summary>
/// Command to create a new user (without response)
/// </summary>
public record CreateUserCommand(string Username, string Email) : IRequest;

