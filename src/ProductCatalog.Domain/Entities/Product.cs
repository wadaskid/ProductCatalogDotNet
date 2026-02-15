namespace ProductCatalog.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; private set; }

    // For concurrency
    public Guid Version { get; set; }

    public void AddStock(int quantity)
    {
        if (quantity < 0) throw new ArgumentException("Quantity to add must be positive.");
        StockQuantity += quantity;
    }

    public void RemoveStock(int quantity)
    {
        if (quantity < 0) throw new ArgumentException("Quantity to remove must be positive.");
        if (StockQuantity < quantity)
            throw new Exceptions.InsufficientStockException($"Insufficient stock for product {Name}. Requested: {quantity}, Available: {StockQuantity}");

        StockQuantity -= quantity;
    }

    public void SetStock(int quantity)
    {
        if (quantity < 0) throw new ArgumentException("Stock quantity cannot be negative.");
        StockQuantity = quantity;
    }

    // For EF Core
    private Product() { }

    public Product(Guid id, string name, string description, decimal price, int stockQuantity)
    {
        Id = id;
        Name = name;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
    }
}
