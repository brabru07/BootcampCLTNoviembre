using BootcampCLTNoviembre.Application.Abstractions;
using BootcampCLTNoviembre.Application.Exceptions;
using BootcampCLTNoviembre.Application.Products.Dtos;
using BootcampCLTNoviembre.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace BootcampCLTNoviembre.Application.Products;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IProductRepository repository, ILogger<ProductService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _repository.GetAllAsync(cancellationToken);
        _logger.LogInformation("Se recuperaron {ProductCount} productos", products.Count);
        return products.Select(product => product.ToDto()).ToList();
    }

    public async Task<ProductDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            _logger.LogWarning("Producto {ProductId} no encontrado", id);
            throw new NotFoundException($"No existe un producto con id {id}.");
        }

        return product.ToDto();
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = new Product
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Price = request.Price,
            Stock = request.Stock
        };

        var created = await _repository.AddAsync(product, cancellationToken);
        _logger.LogInformation("Producto {ProductId} creado con nombre {ProductName}", created.Id, created.Name);
        return created.ToDto();
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await _repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            _logger.LogWarning("Intento de actualizar un producto inexistente {ProductId}", id);
            throw new NotFoundException($"No existe un producto con id {id}.");
        }

        product.Name = request.Name.Trim();
        product.Description = request.Description?.Trim();
        product.Price = request.Price;
        product.Stock = request.Stock;

        await _repository.UpdateAsync(product, cancellationToken);
        _logger.LogInformation("Producto {ProductId} actualizado", id);
        return product.ToDto();
    }

    public async Task<ProductDto> PatchAsync(int id, PatchProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await _repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            _logger.LogWarning("Intento de modificar parcialmente un producto inexistente {ProductId}", id);
            throw new NotFoundException($"No existe un producto con id {id}.");
        }

        if (request.Name is not null) product.Name = request.Name.Trim();
        if (request.Description is not null) product.Description = request.Description.Trim();
        if (request.Price is not null) product.Price = request.Price.Value;
        if (request.Stock is not null) product.Stock = request.Stock.Value;

        await _repository.UpdateAsync(product, cancellationToken);
        _logger.LogInformation("Producto {ProductId} modificado parcialmente", id);
        return product.ToDto();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var deleted = await _repository.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            _logger.LogWarning("Intento de eliminar un producto inexistente {ProductId}", id);
            throw new NotFoundException($"No existe un producto con id {id}.");
        }

        _logger.LogInformation("Producto {ProductId} eliminado", id);
    }
}
