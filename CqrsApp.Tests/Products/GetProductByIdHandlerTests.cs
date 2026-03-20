using FluentAssertions;
using CqrsApp.Exceptions;
using CqrsApp.Features.Products.Queries.GetById;
using Xunit;

namespace CqrsApp.Tests.Products;

public class GetProductByIdHandlerTests : HandlerTestBase
{
    private readonly GetProductByIdHandler _handler;

    public GetProductByIdHandlerTests()
    {
        _handler = new GetProductByIdHandler(Db);
    }

    [Fact]
    public async Task Handle_ExistingId_ReturnsProduct()
    {
        var seeded = await SeedProductAsync("Laptop");

        var result = await _handler.Handle(
            new GetProductByIdQuery(seeded.Id), CancellationToken.None);

        result.Should().NotBeNull();
    }

    [Fact]
    public async Task Handle_ExistingId_ReturnsCorrectId()
    {
        var seeded = await SeedProductAsync();

        var result = await _handler.Handle(
            new GetProductByIdQuery(seeded.Id), CancellationToken.None);

        result.Id.Should().Be(seeded.Id);
    }

    [Fact]
    public async Task Handle_ExistingId_ReturnsCorrectName()
    {
        var seeded = await SeedProductAsync("Exact Product Name");

        var result = await _handler.Handle(
            new GetProductByIdQuery(seeded.Id), CancellationToken.None);

        result.Name.Should().Be("Exact Product Name");
    }

    [Fact]
    public async Task Handle_ExistingId_ReturnsCorrectPrice()
    {
        var seeded = await SeedProductAsync(price: 249.99m);

        var result = await _handler.Handle(
            new GetProductByIdQuery(seeded.Id), CancellationToken.None);

        result.Price.Should().Be(249.99m);
    }

    [Fact]
    public async Task Handle_ExistingId_ReturnsCorrectStock()
    {
        var seeded = await SeedProductAsync(stock: 77);

        var result = await _handler.Handle(
            new GetProductByIdQuery(seeded.Id), CancellationToken.None);

        result.Stock.Should().Be(77);
    }

    [Fact]
    public async Task Handle_ExistingId_ReturnsCorrectCategory()
    {
        var seeded = await SeedProductAsync(category: "Tools");

        var result = await _handler.Handle(
            new GetProductByIdQuery(seeded.Id), CancellationToken.None);

        result.Category.Should().Be("Tools");
    }

    [Fact]
    public async Task Handle_ExistingId_ReturnsCorrectDescription()
    {
        var seeded = await SeedProductAsync(description: "Detailed description");

        var result = await _handler.Handle(
            new GetProductByIdQuery(seeded.Id), CancellationToken.None);

        result.Description.Should().Be("Detailed description");
    }

    [Fact]
    public async Task Handle_ExistingId_ReturnsCreatedAt()
    {
        var before = DateTime.UtcNow.AddSeconds(-1);
        var seeded = await SeedProductAsync();

        var result = await _handler.Handle(
            new GetProductByIdQuery(seeded.Id), CancellationToken.None);

        result.CreatedAt.Should().BeAfter(before);
    }

    [Fact]
    public async Task Handle_ExistingId_UpdatedAtIsNull()
    {
        var seeded = await SeedProductAsync();

        var result = await _handler.Handle(
            new GetProductByIdQuery(seeded.Id), CancellationToken.None);

        result.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task Handle_NonExistentId_ThrowsProductNotFoundException()
    {
        var act = () => _handler.Handle(
            new GetProductByIdQuery(99999), CancellationToken.None);

        await act.Should().ThrowAsync<ProductNotFoundException>();
    }

    [Fact]
    public async Task Handle_NonExistentId_ExceptionContainsProductId()
    {
        var ex = await Record.ExceptionAsync(() =>
            _handler.Handle(new GetProductByIdQuery(42), CancellationToken.None));

        ex.Should().BeOfType<ProductNotFoundException>();
        ((ProductNotFoundException)ex!).ProductId.Should().Be(42);
    }

    [Fact]
    public async Task Handle_ZeroId_ThrowsProductNotFoundException()
    {
        var act = () => _handler.Handle(
            new GetProductByIdQuery(0), CancellationToken.None);

        await act.Should().ThrowAsync<ProductNotFoundException>();
    }

    [Fact]
    public async Task Handle_NegativeId_ThrowsProductNotFoundException()
    {
        var act = () => _handler.Handle(
            new GetProductByIdQuery(-1), CancellationToken.None);

        await act.Should().ThrowAsync<ProductNotFoundException>();
    }

    [Fact]
    public async Task Handle_ReturnsCorrectProduct_WhenMultipleExist()
    {
        var p1 = await SeedProductAsync("First");
        var p2 = await SeedProductAsync("Second");
        var p3 = await SeedProductAsync("Third");

        var result = await _handler.Handle(
            new GetProductByIdQuery(p2.Id), CancellationToken.None);

        result.Id.Should().Be(p2.Id);
        result.Name.Should().Be("Second");
    }

    [Fact]
    public async Task Handle_ReturnsDtoNotEntity()
    {
        var seeded = await SeedProductAsync();

        var result = await _handler.Handle(
            new GetProductByIdQuery(seeded.Id), CancellationToken.None);

        result.Should().BeOfType<CqrsApp.Models.ProductDto>();
    }

    [Fact]
    public async Task Handle_AfterDeletedProduct_ThrowsProductNotFoundException()
    {
        var seeded = await SeedProductAsync();
        Db.Products.Remove(Db.Products.Find(seeded.Id)!);
        await Db.SaveChangesAsync();

        var act = () => _handler.Handle(
            new GetProductByIdQuery(seeded.Id), CancellationToken.None);

        await act.Should().ThrowAsync<ProductNotFoundException>();
    }
}
