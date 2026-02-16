using ProductCatalog.Application.DTOs;

namespace ProductCatalog.Application.Interfaces;

public interface IProductService
{
    Task<ProductDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<ProductDto>> GetAllAsync();
    Task<ProductDto> CreateAsync(CreateProductDto createProductDto);
    Task UpdateAsync(Guid id, UpdateProductDto updateProductDto);
    Task DeleteAsync(Guid id);
}

public interface IOrderService
{
    Task<OrderDto> PlaceOrderAsync(PlaceOrderDto placeOrderDto);
    Task<OrderDto?> GetOrderByIdAsync(Guid id);
    Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
}
