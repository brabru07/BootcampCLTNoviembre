using System.ComponentModel.DataAnnotations;

namespace BootcampCLTNoviembre.Application.Products.Dtos;

public sealed record UpdateProductRequest(
    [property: Required, StringLength(200, MinimumLength = 1)] string Name,
    [property: StringLength(1000)] string? Description,
    [property: Range(0.01, 1000000.0)] decimal Price,
    [property: Range(0, int.MaxValue)] int Stock);
