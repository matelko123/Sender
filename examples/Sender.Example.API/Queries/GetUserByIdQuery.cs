using Sender.Messaging;

namespace Sender.Example.API.Queries;

/// <summary>
/// Query to get user by ID (with response)
/// </summary>
public record GetUserByIdQuery(Guid UserId) : IRequest<UserDto>;

public record UserDto(Guid Id, string Username, string Email, string Status);

