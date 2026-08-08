using Microsoft.Extensions.DependencyInjection;

namespace FlashDrop.Cqrs.Abstractions;

// Minimal reflection-based dispatcher - resolves the matching
// ICommandHandler<,>/IQueryHandler<,> from DI and invokes it. This is
// intentionally small: it's a drop-in replacement for MediatR's Send()
// for a project this size, with no external dependency or licensing
// surface. Swap it for MediatR (or add pipeline behaviors for
// validation/logging here) without touching any Command, Query, or
// handler - they only depend on the interfaces above.
public class Dispatcher(IServiceProvider services) : IDispatcher
{
    public Task<TResponse> Send<TResponse>(ICommand<TResponse> command, CancellationToken ct = default)
    {
        var handlerType = typeof(ICommandHandler<,>).MakeGenericType(command.GetType(), typeof(TResponse));
        dynamic handler = services.GetRequiredService(handlerType);
        return handler.Handle((dynamic)command, ct);
    }

    public Task<TResponse> Send<TResponse>(IQuery<TResponse> query, CancellationToken ct = default)
    {
        var handlerType = typeof(IQueryHandler<,>).MakeGenericType(query.GetType(), typeof(TResponse));
        dynamic handler = services.GetRequiredService(handlerType);
        return handler.Handle((dynamic)query, ct);
    }
}
