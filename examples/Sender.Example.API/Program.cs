using Sender.Core.Configuration;
using Sender.Example.API.Commands;
using Sender.Example.API.Queries;
using Sender.Messaging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

// Rejestracja Sender CQRS
builder.Services.AddSender(config =>
{
    // Rejestracja handlerów z obecnego assembly
    config.RegisterHandlersFromAssemblyContaining<Program>();
    
    // Można też zarejestrować z wielu assembly:
    // config.RegisterHandlersFromAssemblies(
    //     typeof(Program).Assembly,
    //     typeof(SomeOtherType).Assembly
    // );
    
    // Walidacja czy wszystkie requesty mają handlery (domyślnie włączona)
    // config.DisableHandlerValidation(); // Odkomentuj aby wyłączyć
});

var app = builder.Build();

app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

// Przykładowe endpointy CQRS

// Command bez odpowiedzi
app.MapPost("/users", async (CreateUserCommand command, ISender sender) =>
{
    await sender.SendAsync(command);
    return Results.Ok(new { message = "User created successfully" });
})
.WithName("CreateUser")
.WithOpenApi();

// Command bez odpowiedzi
app.MapPut("/users/{userId}/status", async (Guid userId, string status, ISender sender) =>
{
    var command = new UpdateUserStatusCommand(userId, status);
    await sender.SendAsync(command);
    return Results.Ok(new { message = "User status updated successfully" });
})
.WithName("UpdateUserStatus")
.WithOpenApi();

// Query z odpowiedzią
app.MapGet("/users/{userId}", async (Guid userId, ISender sender) =>
{
    var query = new GetUserByIdQuery(userId);
    var user = await sender.SendAsync(query);
    return Results.Ok(user);
})
.WithName("GetUserById")
.WithOpenApi();

// Query z odpowiedzią
app.MapGet("/users", async (ISender sender) =>
{
    var query = new GetAllUsersQuery();
    var users = await sender.SendAsync(query);
    return Results.Ok(users);
})
.WithName("GetAllUsers")
.WithOpenApi();

app.Run();