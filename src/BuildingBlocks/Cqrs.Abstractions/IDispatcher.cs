namespace FlashDrop.Cqrs.Abstractions;

// What the Api layer depends on. Controllers/minimal API endpoints
// never see a handler directly - they build a command or query and
// hand it to this. Keeps endpoints thin, per Microsoft's eShopOnWeb
// guidance: "Minimize logic in controllers/endpoints; delegate to the
// application layer via commands and queries."
public interface IDispatcher
{
    Task<TResponse> Send<TResponse>(ICommand<TResponse> command, CancellationToken ct = default);
    Task<TResponse> Send<TResponse>(IQuery<TResponse> query, CancellationToken ct = default);
}
