using Sender.Example.API.Queries;
using Sender.Messaging;

namespace Sender.Example.API.Handlers;

/// <summary>
/// Handler for GetAllUsersQuery
/// </summary>
public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<UserDto>>
{
    private readonly ILogger<GetAllUsersQueryHandler> _logger;

    public GetAllUsersQueryHandler(ILogger<GetAllUsersQueryHandler> logger)
    {
        _logger = logger;
    }

    public Task<List<UserDto>> HandleAsync(GetAllUsersQuery request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting all users");

        // Tutaj logika pobierania użytkowników z bazy danych
        // var users = await _userRepository.GetAllAsync(cancellationToken);

        // Przykładowe dane
        var users = new List<UserDto>
        {
            new(Guid.NewGuid(), "JohnDoe", "john.doe@example.com", "Active"),
            new(Guid.NewGuid(), "JaneSmith", "jane.smith@example.com", "Active"),
            new(Guid.NewGuid(), "BobJohnson", "bob.johnson@example.com", "Inactive")
        };

        return Task.FromResult(users);
    }
}

