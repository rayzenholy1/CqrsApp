using MediatR;
using Microsoft.EntityFrameworkCore;
using CqrsApp.Data;
using CqrsApp.Exceptions;
using CqrsApp.Models;

namespace CqrsApp.Features.Products.Queries.GetById;

public sealed record GetProductByIdQuery(int Id) : IRequest<ProductDto>;

public sealed class GetProductByIdHandler
    : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    private readonly AppDbContext _ctx;

    public GetProductByIdHandler(AppDbContext ctx) => _ctx = ctx;

    public async Task<ProductDto> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        var product = await _ctx.Products
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken)
            ?? throw new ProductNotFoundException(request.Id);

        return ProductDto.FromEntity(product);
    }
}
