using Sender.Messaging;

namespace Sender.Example.API.Commands;

/// <summary>
/// Command to update user status
/// </summary>
public record UpdateUserStatusCommand(Guid UserId, string Status) : IRequest;

