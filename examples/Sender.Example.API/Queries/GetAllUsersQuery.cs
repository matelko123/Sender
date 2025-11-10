using Sender.Messaging;

namespace Sender.Example.API.Queries;

/// <summary>
/// Query to get all users
/// </summary>
public record GetAllUsersQuery : IRequest<List<UserDto>>;

