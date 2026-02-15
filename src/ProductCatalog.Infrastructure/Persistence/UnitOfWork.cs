using ProductCatalog.Domain.Interfaces;

namespace ProductCatalog.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private readonly IProductRepository _products;
    private readonly IOrderRepository _orders;

    public UnitOfWork(AppDbContext context, IProductRepository products, IOrderRepository orders)
    {
        _context = context;
        _products = products;
        _orders = orders;
    }

    public IProductRepository Products => _products;
    public IOrderRepository Orders => _orders;

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException ex)
        {
            throw new ProductCatalog.Domain.Exceptions.ConcurrencyException("A concurrency conflict occurred.", ex);
        }
    }

    public void ClearTracker()
    {
        _context.ChangeTracker.Clear();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
