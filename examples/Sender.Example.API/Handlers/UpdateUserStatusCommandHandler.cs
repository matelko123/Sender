using Sender.Example.API.Commands;
using Sender.Messaging;

namespace Sender.Example.API.Handlers;

/// <summary>
/// Handler for UpdateUserStatusCommand
/// </summary>
public class UpdateUserStatusCommandHandler : IRequestHandler<UpdateUserStatusCommand>
{
    private readonly ILogger<UpdateUserStatusCommandHandler> _logger;

    public UpdateUserStatusCommandHandler(ILogger<UpdateUserStatusCommandHandler> logger)
    {
        _logger = logger;
    }

    public Task HandleAsync(UpdateUserStatusCommand request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating status for user {UserId} to {Status}", 
            request.UserId, request.Status);

        // Tutaj logika aktualizacji statusu użytkownika
        // await _userRepository.UpdateStatusAsync(request.UserId, request.Status, cancellationToken);

        return Task.CompletedTask;
    }
}

