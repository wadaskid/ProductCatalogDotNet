using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using ProductCatalog.Application.DTOs;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Infrastructure.Persistence;
using ProductCatalog.ApiTests.Helpers;

namespace ProductCatalog.ApiTests;

public class IntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly CustomWebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public IntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task SeedProduct(Product product)
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        context.Products.Add(product);
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task GetProducts_ReturnsEmptyList_WhenNoProducts()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/products");

        // Assert
        response.EnsureSuccessStatusCode();
        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        Assert.NotNull(products);
    }

    [Fact]
    public async Task PlaceOrder_DecreasesStock_WhenStockIsAvailable()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var initialStock = 10;
        var orderQuantity = 3;
        await SeedProduct(new Product(productId, "Test Product", "Desc", 100m, initialStock));

        var orderRequest = new PlaceOrderDto(new List<OrderItemRequestDto>
        {
            new OrderItemRequestDto(productId, orderQuantity)
        });

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/orders", orderRequest);

        // Assert
        response.EnsureSuccessStatusCode();
        var order = await response.Content.ReadFromJsonAsync<OrderDto>();
        Assert.NotNull(order);
        Assert.Single(order.Items);
        Assert.Equal(orderQuantity, order.Items[0].Quantity);

        // Verify stock
        var productResponse = await _client.GetAsync($"/api/v1/products/{productId}");
        var product = await productResponse.Content.ReadFromJsonAsync<ProductDto>();
        Assert.Equal(initialStock - orderQuantity, product!.StockQuantity);
    }

    [Fact]
    public async Task PlaceOrder_ReturnsBadRequest_WhenStockIsInsufficient()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var initialStock = 2;
        var orderQuantity = 5;
        await SeedProduct(new Product(productId, "Test Product", "Desc", 100m, initialStock));

        var orderRequest = new PlaceOrderDto(new List<OrderItemRequestDto>
        {
            new OrderItemRequestDto(productId, orderQuantity)
        });

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/orders", orderRequest);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ConcurrentOrders_ShouldNotOversell()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var initialStock = 5;
        var orderQuantity = 1;
        var numberOfConcurrentRequests = 10;
        await SeedProduct(new Product(productId, "Concurrent Product", "Desc", 100m, initialStock));

        var orderRequest = new PlaceOrderDto(new List<OrderItemRequestDto>
        {
            new OrderItemRequestDto(productId, orderQuantity)
        });

        // Act
        var tasks = new List<Task<HttpResponseMessage>>();
        for (int i = 0; i < numberOfConcurrentRequests; i++)
        {
            tasks.Add(_client.PostAsJsonAsync("/api/v1/orders", orderRequest));
        }

        var responses = await Task.WhenAll(tasks);

        // Assert
        var successfulOrders = responses.Count(r => r.StatusCode == HttpStatusCode.Created);

        // The number of successful orders should not exceed initial stock
        Assert.True(successfulOrders <= initialStock, $"Oversold! Successful orders: {successfulOrders}, Initial stock: {initialStock}");

        // Verify that total sold + remaining stock == initial stock
        var productResponse = await _client.GetAsync($"/api/v1/products/{productId}");
        var product = await productResponse.Content.ReadFromJsonAsync<ProductDto>();
        Assert.Equal(initialStock, successfulOrders + product!.StockQuantity);
    }

    [Fact]
    public async Task GetAllOrders_ReturnsOrders_WhenOrdersExist()
    {
        // Arrange
        var productId = Guid.NewGuid();
        await SeedProduct(new Product(productId, "Test Product", "Desc", 100m, 10));

        var orderRequest = new PlaceOrderDto(new List<OrderItemRequestDto>
        {
            new OrderItemRequestDto(productId, 1)
        });

        await _client.PostAsJsonAsync("/api/v1/orders", orderRequest);

        // Act
        var response = await _client.GetAsync("/api/v1/orders");

        // Assert
        response.EnsureSuccessStatusCode();
        var orders = await response.Content.ReadFromJsonAsync<List<OrderDto>>();
        Assert.NotNull(orders);
        Assert.NotEmpty(orders);
    }
}
