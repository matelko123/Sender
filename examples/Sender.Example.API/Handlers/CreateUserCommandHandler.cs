using Sender.Example.API.Commands;
using Sender.Messaging;

namespace Sender.Example.API.Handlers;

/// <summary>
/// Handler for CreateUserCommand
/// </summary>
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand>
{
    private readonly ILogger<CreateUserCommandHandler> _logger;

    public CreateUserCommandHandler(ILogger<CreateUserCommandHandler> logger)
    {
        _logger = logger;
    }

    public Task HandleAsync(CreateUserCommand request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating user with username: {Username} and email: {Email}", 
            request.Username, request.Email);

        // Tutaj logika zapisu użytkownika do bazy danych
        // await _userRepository.AddAsync(user, cancellationToken);

        return Task.CompletedTask;
    }
}

