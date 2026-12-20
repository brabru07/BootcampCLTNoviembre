using BootcampCLTNoviembre.Application.Abstractions;
using BootcampCLTNoviembre.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BootcampCLTNoviembre.Infrastructure.Persistence;

internal sealed class EfProductRepository : IProductRepository
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<EfProductRepository> _logger;

    public EfProductRepository(AppDbContext dbContext, ILogger<EfProductRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .OrderBy(product => product.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Products
            .FirstOrDefaultAsync(product => product.Id == id, cancellationToken);
    }

    public async Task<Product> AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogDebug("Producto {ProductId} persistido en PostgreSQL", product.Id);
        return product;
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        var entry = _dbContext.Entry(product);
        if (entry.State == EntityState.Detached)
        {
            var exists = await _dbContext.Products
                .AsNoTracking()
                .AnyAsync(existing => existing.Id == product.Id, cancellationToken);

            if (!exists)
            {
                return false;
            }

            _dbContext.Products.Update(product);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogDebug("Producto {ProductId} actualizado en PostgreSQL", product.Id);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _dbContext.Products
            .FirstOrDefaultAsync(existing => existing.Id == id, cancellationToken);

        if (product is null)
        {
            return false;
        }

        _dbContext.Products.Remove(product);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogDebug("Producto {ProductId} eliminado de PostgreSQL", id);
        return true;
    }
}
