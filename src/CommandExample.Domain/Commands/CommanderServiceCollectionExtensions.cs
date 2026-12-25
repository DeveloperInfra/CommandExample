using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace CommandExample.Domain.Commands;

/// <summary>Sets up the dispatcher in dependency injection.</summary>
public static class CommanderServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="ICommander"/> and every handler in an assembly. Checking the handlers here means a
    /// mistake stops the app from starting, rather than failing when the request is first sent.
    /// </summary>
    /// <remarks>Behaviors are registered separately, because their order matters.</remarks>
    /// <param name="services">The services to add to.</param>
    /// <param name="assembly">The assembly holding the requests and their handlers.</param>
    /// <returns>The same services, so calls can be chained.</returns>
    /// <exception cref="InvalidOperationException">A request doesn't have exactly one handler.</exception>
    public static IServiceCollection AddCommander(this IServiceCollection services, Assembly assembly) =>
        services.AddCommander(assembly.GetTypes());

    /// <summary>Registers handlers from a given set of types, so tests can try out invalid combinations.</summary>
    /// <param name="services">The services to add to.</param>
    /// <param name="types">The requests and handlers to register.</param>
    /// <returns>The same services, so calls can be chained.</returns>
    /// <exception cref="InvalidOperationException">A request doesn't have exactly one handler.</exception>
    internal static IServiceCollection AddCommander(this IServiceCollection services, IEnumerable<Type> types)
    {
        var concreteTypes = types
            .Where(type => type is { IsAbstract: false, IsInterface: false, IsGenericTypeDefinition: false })
            .ToList();

        var handlers = concreteTypes
            .SelectMany(type => ClosedInterfaces(type, typeof(IRequestHandler<,>))
                .Select(service => (Service: service, Implementation: type)))
            .ToLookup(handler => handler.Service, handler => handler.Implementation);

        var expectedServices = concreteTypes
            .SelectMany(type => ClosedInterfaces(type, typeof(IRequest<>))
                .Select(request => typeof(IRequestHandler<,>).MakeGenericType(type, request.GenericTypeArguments[0])));

        var problems = expectedServices
            .Union(handlers.Select(group => group.Key))
            .Where(service => handlers[service].Count() != 1)
            .Select(service => Describe(service, handlers[service]))
            .ToList();

        if (problems.Count > 0)
        {
            throw new InvalidOperationException(
                "Every request needs exactly one handler. " + string.Join(" ", problems));
        }

        foreach (var handler in handlers)
        {
            services.AddTransient(handler.Key, handler.Single());
        }

        return services.AddTransient<ICommander, Commander>();
    }

    /// <summary>
    /// Finds each version of a generic interface that a type implements, such as <c>IRequest&lt;Unit&gt;</c> for
    /// <c>IRequest&lt;&gt;</c>.
    /// </summary>
    private static IEnumerable<Type> ClosedInterfaces(Type type, Type openInterface) =>
        type.GetInterfaces().Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == openInterface);

    /// <summary>Explains what is wrong with the handlers for one request.</summary>
    private static string Describe(Type service, IEnumerable<Type> implementations)
    {
        var request = service.GenericTypeArguments[0].Name;
        var names = string.Join(", ", implementations.Select(type => type.FullName));

        return names.Length == 0 ? $"{request} has none." : $"{request} has several: {names}.";
    }
}
