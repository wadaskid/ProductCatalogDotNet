namespace ProductCatalog.Domain.Entities;

public class Order
{
    public Guid Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public List<OrderItem> Items { get; set; } = new();

    private Order() { }

    public Order(Guid id, List<OrderItem> items)
    {
        Id = id;
        OrderDate = DateTime.UtcNow;
        Items = items;
        TotalPrice = items.Sum(x => x.UnitPrice * x.Quantity);
    }
}

public class OrderItem
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    private OrderItem() { }

    public OrderItem(Guid id, Guid productId, int quantity, decimal unitPrice)
    {
        Id = id;
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }
}
