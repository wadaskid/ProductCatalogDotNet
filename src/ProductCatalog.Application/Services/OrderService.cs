using AutoMapper;
using ProductCatalog.Application.DTOs;
using ProductCatalog.Application.Interfaces;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Interfaces;

namespace ProductCatalog.Application.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OrderService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<OrderDto> PlaceOrderAsync(PlaceOrderDto placeOrderDto)
    {
        int maxRetries = 10;
        int delay = 50; // ms

        for (int i = 0; i <= maxRetries; i++)
        {
            try
            {
                return await PlaceOrderInternalAsync(placeOrderDto);
            }
            catch (ProductCatalog.Domain.Exceptions.ConcurrencyException)
            {
                if (i == maxRetries) throw;
                _unitOfWork.ClearTracker();
                await Task.Delay(delay * (i + 1));
            }
        }

        throw new Exception("Failed to place order after retries.");
    }

    private async Task<OrderDto> PlaceOrderInternalAsync(PlaceOrderDto placeOrderDto)
    {
        var orderItems = new List<OrderItem>();

        foreach (var itemRequest in placeOrderDto.Items)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(itemRequest.ProductId);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {itemRequest.ProductId} not found.");
            }

            // Domain logic handles stock check and decrement
            product.RemoveStock(itemRequest.Quantity);

            _unitOfWork.Products.Update(product);

            var orderItem = new OrderItem(Guid.NewGuid(), product.Id, itemRequest.Quantity, product.Price);
            orderItems.Add(orderItem);
        }

        var order = new Order(Guid.NewGuid(), orderItems);
        await _unitOfWork.Orders.AddAsync(order);

        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<OrderDto>(order);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(Guid id)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id);
        return _mapper.Map<OrderDto>(order);
    }

    public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
    {
        var orders = await _unitOfWork.Orders.GetAllAsync();
        return _mapper.Map<IEnumerable<OrderDto>>(orders);
    }
}
