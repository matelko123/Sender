using System.Reflection;

namespace Sender.Core.Configuration;

/// <summary>
/// Configuration for the Sender CQRS implementation
/// </summary>
public class SenderConfiguration
{
    internal List<Assembly> Assemblies { get; } = new();
    internal bool ValidateHandlersOnStartup { get; set; } = true;

    /// <summary>
    /// Registers handlers from the specified assemblies
    /// </summary>
    public SenderConfiguration RegisterHandlersFromAssemblies(params Assembly[] assemblies)
    {
        if (assemblies == null || assemblies.Length == 0)
            throw new ArgumentException("At least one assembly must be provided", nameof(assemblies));

        Assemblies.AddRange(assemblies);
        return this;
    }

    /// <summary>
    /// Registers handlers from the assembly containing the specified type
    /// </summary>
    public SenderConfiguration RegisterHandlersFromAssemblyContaining<T>()
    {
        Assemblies.Add(typeof(T).Assembly);
        return this;
    }

    /// <summary>
    /// Disables validation of handlers on startup
    /// </summary>
    public SenderConfiguration DisableHandlerValidation()
    {
        ValidateHandlersOnStartup = false;
        return this;
    }
}

