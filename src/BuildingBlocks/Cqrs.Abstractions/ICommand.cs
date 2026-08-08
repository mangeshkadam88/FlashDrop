namespace FlashDrop.Cqrs.Abstractions;

// A write operation that changes state. One handler per command.
public interface ICommand<out TResponse> { }

public interface ICommandHandler<in TCommand, TResponse> where TCommand : ICommand<TResponse>
{
    Task<TResponse> Handle(TCommand command, CancellationToken ct = default);
}
