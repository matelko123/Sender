# Sender - CQRS Library

Lekka i wydajna biblioteka CQRS (Command Query Responsibility Segregation) dla .NET 9.0.

## 📦 Struktura Projektu

- **Sender.Messaging** - Interfejsy i abstrakcje (IRequest, IRequestHandler, ISender)
- **Sender.Core** - Implementacja Sender oraz rejestracja handlerów w DI
- **Sender.Example.API** - Przykładowa aplikacja demonstrująca użycie

## 🚀 Instalacja

Dodaj referencje do swoich projektów:

```xml
<ItemGroup>
    <ProjectReference Include="path\to\Sender.Core\Sender.Core.csproj" />
    <ProjectReference Include="path\to\Sender.Messaging\Sender.Messaging.csproj" />
</ItemGroup>
```

## 📖 Podstawowe Koncepcje

### IRequest - Requesty bez odpowiedzi (Commands)

```csharp
using Sender.Messaging;

public record CreateUserCommand(string Username, string Email) : IRequest;
```

### IRequest<TResponse> - Requesty z odpowiedzią (Queries)

```csharp
using Sender.Messaging;

public record GetUserByIdQuery(Guid UserId) : IRequest<UserDto>;

public record UserDto(Guid Id, string Username, string Email, string Status);
```

### IRequestHandler - Handlery

#### Handler bez odpowiedzi

```csharp
using Sender.Messaging;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand>
{
    private readonly ILogger<CreateUserCommandHandler> _logger;

    public CreateUserCommandHandler(ILogger<CreateUserCommandHandler> logger)
    {
        _logger = logger;
    }

    public async Task HandleAsync(CreateUserCommand request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating user: {Username}", request.Username);
        // Twoja logika biznesowa
    }
}
```

#### Handler z odpowiedzią

```csharp
using Sender.Messaging;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto>
{
    private readonly IUserRepository _repository;

    public GetUserByIdQueryHandler(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<UserDto> HandleAsync(GetUserByIdQuery request, CancellationToken cancellationToken = default)
    {
        var user = await _repository.GetByIdAsync(request.UserId, cancellationToken);
        return new UserDto(user.Id, user.Username, user.Email, user.Status);
    }
}
```

## ⚙️ Konfiguracja

### Rejestracja w Program.cs

```csharp
using Sender.Core.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Rejestracja Sender CQRS
builder.Services.AddSender(config =>
{
    // Rejestracja handlerów z assembly zawierającego typ Program
    config.RegisterHandlersFromAssemblyContaining<Program>();
    
    // LUB rejestracja z wielu assembly
    config.RegisterHandlersFromAssemblies(
        typeof(Program).Assembly,
        typeof(SomeOtherType).Assembly
    );
    
    // Opcjonalnie: wyłącz walidację handlerów przy starcie
    // config.DisableHandlerValidation();
});

var app = builder.Build();
```

## 🎯 Użycie

### W kontrolerach / endpointach

```csharp
using Sender.Messaging;

// Minimal API
app.MapPost("/users", async (CreateUserCommand command, ISender sender) =>
{
    await sender.SendAsync(command);
    return Results.Ok(new { message = "User created successfully" });
});

app.MapGet("/users/{userId}", async (Guid userId, ISender sender) =>
{
    var query = new GetUserByIdQuery(userId);
    var user = await sender.SendAsync(query);
    return Results.Ok(user);
});
```

### W serwisach

```csharp
public class UserService
{
    private readonly ISender _sender;

    public UserService(ISender sender)
    {
        _sender = sender;
    }

    public async Task CreateUserAsync(string username, string email)
    {
        var command = new CreateUserCommand(username, email);
        await _sender.SendAsync(command);
    }

    public async Task<UserDto> GetUserAsync(Guid userId)
    {
        var query = new GetUserByIdQuery(userId);
        return await _sender.SendAsync(query);
    }
}
```

## ✨ Funkcje

### ✅ Automatyczna walidacja handlerów

Podczas startu aplikacji, biblioteka automatycznie sprawdza czy wszystkie requesty mają zarejestrowane handlery. Jeśli brakuje handlera, zostanie rzucony wyjątek z informacją o brakujących handlerach.

```
InvalidOperationException: The following requests do not have registered handlers: 
CreateOrderCommand, UpdateInventoryCommand. 
Please implement and register handlers for all requests, 
or disable validation using DisableHandlerValidation().
```

### ✅ Obsługa błędów

Jeśli spróbujesz wysłać request bez zarejestrowanego handlera:

```csharp
throw new HandlerNotFoundException(typeof(TRequest));
// Message: "Handler for request type 'CreateUserCommand' was not found. 
// Please ensure the handler is registered in the DI container."
```

### ✅ Dependency Injection

Wszystkie handlery są automatycznie rejestrowane w kontenerze DI jako `Scoped`. Możesz wstrzykiwać do nich dowolne zależności:

```csharp
public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IEmailService _emailService;
    private readonly ILogger<CreateOrderCommandHandler> _logger;

    public CreateOrderCommandHandler(
        IOrderRepository orderRepository,
        IEmailService emailService,
        ILogger<CreateOrderCommandHandler> logger)
    {
        _orderRepository = orderRepository;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task HandleAsync(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        // Twoja logika
    }
}
```

## 🧪 Testowanie

Dzięki interfejsom, łatwo mockować zależności w testach:

```csharp
[Fact]
public async Task Should_Send_Command_Successfully()
{
    // Arrange
    var senderMock = new Mock<ISender>();
    var command = new CreateUserCommand("john", "john@example.com");
    
    // Act
    await senderMock.Object.SendAsync(command);
    
    // Assert
    senderMock.Verify(x => x.SendAsync(command, default), Times.Once);
}
```

## 📊 Przykłady

Sprawdź pełne przykłady w projekcie `Sender.Example.API`:

- **Commands**: `CreateUserCommand`, `UpdateUserStatusCommand`
- **Queries**: `GetUserByIdQuery`, `GetAllUsersQuery`
- **Handlers**: Pełne implementacje z loggingiem
- **Endpoints**: Przykłady użycia w Minimal API

## 🔧 Uruchomienie Przykładu

```bash
cd examples/Sender.Example.API
dotnet run
```

Następnie otwórz przeglądarkę i przejdź do endpointów:

- `GET /users` - Pobierz wszystkich użytkowników
- `GET /users/{userId}` - Pobierz użytkownika po ID
- `POST /users` - Utwórz nowego użytkownika
- `PUT /users/{userId}/status` - Zaktualizuj status użytkownika

## 📝 Licencja

MIT

