using Sender.Example.API.Queries;
using Sender.Messaging;

namespace Sender.Example.API.Handlers;

/// <summary>
/// Handler for GetUserByIdQuery
/// </summary>
public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto>
{
    private readonly ILogger<GetUserByIdQueryHandler> _logger;

    public GetUserByIdQueryHandler(ILogger<GetUserByIdQueryHandler> logger)
    {
        _logger = logger;
    }

    public Task<UserDto> HandleAsync(GetUserByIdQuery request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting user with ID: {UserId}", request.UserId);

        // Tutaj logika pobierania użytkownika z bazy danych
        // var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);

        // Przykładowe dane
        var user = new UserDto(
            request.UserId,
            "JohnDoe",
            "john.doe@example.com",
            "Active"
        );

        return Task.FromResult(user);
    }
}

