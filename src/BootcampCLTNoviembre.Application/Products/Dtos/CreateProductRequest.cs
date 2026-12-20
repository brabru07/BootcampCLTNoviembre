using System.ComponentModel.DataAnnotations;

namespace BootcampCLTNoviembre.Application.Products.Dtos;

public sealed record CreateProductRequest(
    [Required, StringLength(200, MinimumLength = 1)] string Name,
    [StringLength(1000)] string? Description,
    [Range(0.01, 1000000.0)] decimal Price,
    [Range(0, int.MaxValue)] int Stock);
