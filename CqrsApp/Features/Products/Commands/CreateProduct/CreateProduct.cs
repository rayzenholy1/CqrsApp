using System.ComponentModel.DataAnnotations;
using MediatR;
using CqrsApp.Data;
using CqrsApp.Models;

namespace CqrsApp.Features.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(
    [property: Required(ErrorMessage = "Name is required.")]
    [property: MinLength(1, ErrorMessage = "Name cannot be empty.")]
    [property: MaxLength(200, ErrorMessage = "Name must be at most 200 characters.")]
    string Name,

    [property: MaxLength(1000, ErrorMessage = "Description must be at most 1000 characters.")]
    string? Description,

    [property: Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
    decimal Price,

    [property: Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative.")]
    int Stock,

    [property: MaxLength(100, ErrorMessage = "Category must be at most 100 characters.")]
    string? Category
) : IRequest<ProductDto>;

public sealed class CreateProductHandler
    : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly AppDbContext _ctx;

    public CreateProductHandler(AppDbContext ctx) => _ctx = ctx;

    public async Task<ProductDto> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Product name cannot be empty.", nameof(request.Name));

        if (request.Price <= 0)
            throw new ArgumentException("Price must be greater than zero.", nameof(request.Price));

        if (request.Stock < 0)
            throw new ArgumentException("Stock cannot be negative.", nameof(request.Stock));

        var product = new Product
        {
            Name        = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Price       = request.Price,
            Stock       = request.Stock,
            Category    = request.Category?.Trim(),
            CreatedAt   = DateTime.UtcNow
        };

        _ctx.Products.Add(product);
        await _ctx.SaveChangesAsync(cancellationToken);

        return ProductDto.FromEntity(product);
    }
}
