namespace ProductCatalog.Application.DTOs;

public record ProductDto(Guid Id, string Name, string Description, decimal Price, int StockQuantity);

public record CreateProductDto(string Name, string Description, decimal Price, int StockQuantity);

public record UpdateProductDto(string Name, string Description, decimal Price, int StockQuantity);

public record OrderDto(Guid Id, DateTime OrderDate, decimal TotalPrice, List<OrderItemDto> Items);

public record OrderItemDto(Guid ProductId, int Quantity, decimal UnitPrice);

public record PlaceOrderDto(List<OrderItemRequestDto> Items);

public record OrderItemRequestDto(Guid ProductId, int Quantity);
