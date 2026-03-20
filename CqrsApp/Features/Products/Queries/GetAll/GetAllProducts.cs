using MediatR;
using Microsoft.EntityFrameworkCore;
using CqrsApp.Data;
using CqrsApp.Models;

namespace CqrsApp.Features.Products.Queries.GetAll;

public sealed record GetAllProductsQuery(
    string? Category = null,
    decimal? MaxPrice = null,
    bool InStockOnly = false
) : IRequest<IReadOnlyList<ProductDto>>;

public sealed class GetAllProductsHandler
    : IRequestHandler<GetAllProductsQuery, IReadOnlyList<ProductDto>>
{
    private readonly AppDbContext _ctx;

    public GetAllProductsHandler(AppDbContext ctx) => _ctx = ctx;

    public async Task<IReadOnlyList<ProductDto>> Handle(
        GetAllProductsQuery request,
        CancellationToken cancellationToken)
    {
        var query = _ctx.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Category))
            query = query.Where(p => p.Category == request.Category);

        if (request.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= request.MaxPrice.Value);

        if (request.InStockOnly)
            query = query.Where(p => p.Stock > 0);

        var products = await query
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);

        return products.Select(ProductDto.FromEntity).ToList();
    }
}
