using BootcampCLTNoviembre.Application.Products.Dtos;
using BootcampCLTNoviembre.Domain.Entities;

namespace BootcampCLTNoviembre.Application.Products;

internal static class ProductMappings
{
    public static ProductDto ToDto(this Product product)
        => new(product.Id, product.Name, product.Description, product.Price, product.Stock);
}
