namespace FlashDrop.Cqrs.Abstractions;

// A read operation. Query handlers are free to bypass the domain
// model/repository entirely and project straight from the database -
// that's the actual point of separating them from commands: reads
// don't need to load an aggregate just to throw it away.
public interface IQuery<out TResponse> { }

public interface IQueryHandler<in TQuery, TResponse> where TQuery : IQuery<TResponse>
{
    Task<TResponse> Handle(TQuery query, CancellationToken ct = default);
}
