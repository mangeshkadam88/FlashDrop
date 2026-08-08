using FlashDrop.Cqrs.Abstractions;
using FlashDrop.CatalogService.Application.Interfaces;
using FlashDrop.CatalogService.Domain;

namespace FlashDrop.CatalogService.Application.Commands;

public record ScheduleDropCommand(Guid ProductId, DateTime StartsAtUtc, int TotalUnits) : ICommand<Guid>;

// Schedules a drop window for an existing product. Deliberately does NOT
// touch InventoryService - that's a separate bounded context. Someone
// (an ops workflow, or a follow-on integration event in a fuller build)
// is responsible for provisioning matching InventoryService stock before
// StartsAtUtc; Catalog only owns the "what and when" of the drop.
public class ScheduleDropHandler(IProductRepository products, IDropRepository drops)
    : ICommandHandler<ScheduleDropCommand, Guid>
{
    public async Task<Guid> Handle(ScheduleDropCommand cmd, CancellationToken ct = default)
    {
        var product = await products.GetByIdAsync(cmd.ProductId, ct)
            ?? throw new InvalidOperationException($"Product {cmd.ProductId} does not exist.");

        var drop = new Drop(product.Id, cmd.StartsAtUtc, cmd.TotalUnits);
        await drops.AddAsync(drop, ct);
        await drops.SaveChangesAsync(ct);
        return drop.Id;
    }
}
