using FlashDrop.Cqrs.Abstractions;
using FlashDrop.CatalogService.Application.Interfaces;
using FlashDrop.CatalogService.Domain;

namespace FlashDrop.CatalogService.Application.Commands;

public record CreateProductCommand(string Name, string Description, string ImageUrl, decimal Price) : ICommand<Guid>;

public class CreateProductHandler(IProductRepository repo) : ICommandHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(CreateProductCommand cmd, CancellationToken ct = default)
    {
        // Validation lives on the entity (Product's constructor throws on
        // bad input) - the handler just orchestrates persistence, it
        // doesn't duplicate business rules.
        var product = new Product(cmd.Name, cmd.Description, cmd.ImageUrl, cmd.Price);
        await repo.AddAsync(product, ct);
        await repo.SaveChangesAsync(ct);
        return product.Id;
    }
}
