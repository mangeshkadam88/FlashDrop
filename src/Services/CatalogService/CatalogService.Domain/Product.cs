namespace FlashDrop.CatalogService.Domain;

// The catalog item itself - independent of any specific drop. A product
// can exist without an active drop (e.g. browsing history, past drops).
public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public string ImageUrl { get; private set; } = default!;
    public decimal Price { get; private set; }

    private Product() { } // EF Core

    public Product(string name, string description, string imageUrl, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.", nameof(name));
        if (price <= 0)
            throw new ArgumentException("Price must be positive.", nameof(price));

        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        ImageUrl = imageUrl;
        Price = price;
    }
}
