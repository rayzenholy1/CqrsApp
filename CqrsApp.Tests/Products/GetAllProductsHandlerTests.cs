using FluentAssertions;
using CqrsApp.Features.Products.Queries.GetAll;
using Xunit;

namespace CqrsApp.Tests.Products;

public class GetAllProductsHandlerTests : HandlerTestBase
{
    private readonly GetAllProductsHandler _handler;

    public GetAllProductsHandlerTests()
    {
        _handler = new GetAllProductsHandler(Db);
    }

    [Fact]
    public async Task Handle_EmptyDatabase_ReturnsEmptyList()
    {
        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_OneProduct_ReturnsOneItem()
    {
        await SeedProductAsync("Laptop");

        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        result.Should().HaveCount(1);
    }

    [Fact]
    public async Task Handle_ThreeProducts_ReturnsThreeItems()
    {
        await SeedProductAsync("A");
        await SeedProductAsync("B");
        await SeedProductAsync("C");

        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        result.Should().HaveCount(3);
    }

    [Fact]
    public async Task Handle_ReturnsProductsOrderedByName()
    {
        await SeedProductAsync("Zebra");
        await SeedProductAsync("Apple");
        await SeedProductAsync("Mango");

        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        result.Select(p => p.Name).Should().BeInAscendingOrder();
    }

    [Fact]
    public async Task Handle_ReturnsCorrectId()
    {
        var seeded = await SeedProductAsync("Product");

        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        result.First().Id.Should().Be(seeded.Id);
    }

    [Fact]
    public async Task Handle_ReturnsCorrectName()
    {
        await SeedProductAsync("Exact Name");

        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        result.First().Name.Should().Be("Exact Name");
    }

    [Fact]
    public async Task Handle_ReturnsCorrectPrice()
    {
        await SeedProductAsync(price: 149.99m);

        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        result.First().Price.Should().Be(149.99m);
    }

    [Fact]
    public async Task Handle_ReturnsCorrectStock()
    {
        await SeedProductAsync(stock: 42);

        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        result.First().Stock.Should().Be(42);
    }

    [Fact]
    public async Task Handle_ReturnsCorrectCategory()
    {
        await SeedProductAsync(category: "Electronics");

        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        result.First().Category.Should().Be("Electronics");
    }

    [Fact]
    public async Task Handle_ReturnsCorrectDescription()
    {
        await SeedProductAsync(description: "A great product");

        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        result.First().Description.Should().Be("A great product");
    }

    [Fact]
    public async Task Handle_FilterByCategory_ReturnsOnlyMatchingProducts()
    {
        await SeedProductAsync("Laptop",  category: "Electronics");
        await SeedProductAsync("T-Shirt", category: "Clothing");
        await SeedProductAsync("Phone",   category: "Electronics");

        var result = await _handler.Handle(
            new GetAllProductsQuery(Category: "Electronics"), CancellationToken.None);

        result.Should().HaveCount(2);
        result.Should().OnlyContain(p => p.Category == "Electronics");
    }

    [Fact]
    public async Task Handle_FilterByCategory_NonExistentCategory_ReturnsEmpty()
    {
        await SeedProductAsync(category: "Electronics");

        var result = await _handler.Handle(
            new GetAllProductsQuery(Category: "Books"), CancellationToken.None);

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_FilterByMaxPrice_ReturnsOnlyAffordableProducts()
    {
        await SeedProductAsync("Cheap",     price: 50m);
        await SeedProductAsync("Medium",    price: 100m);
        await SeedProductAsync("Expensive", price: 200m);

        var result = await _handler.Handle(
            new GetAllProductsQuery(MaxPrice: 100m), CancellationToken.None);

        result.Should().HaveCount(2);
        result.Should().OnlyContain(p => p.Price <= 100m);
    }

    [Fact]
    public async Task Handle_FilterByMaxPrice_ExactBoundary_IsIncluded()
    {
        await SeedProductAsync(price: 100m);

        var result = await _handler.Handle(
            new GetAllProductsQuery(MaxPrice: 100m), CancellationToken.None);

        result.Should().HaveCount(1);
    }

    [Fact]
    public async Task Handle_FilterByMaxPrice_AllAboveMax_ReturnsEmpty()
    {
        await SeedProductAsync(price: 500m);
        await SeedProductAsync(price: 600m);

        var result = await _handler.Handle(
            new GetAllProductsQuery(MaxPrice: 100m), CancellationToken.None);

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_InStockOnly_ReturnsOnlyProductsWithStock()
    {
        await SeedProductAsync("In Stock",  stock: 5);
        await SeedProductAsync("No Stock",  stock: 0);
        await SeedProductAsync("More Stock", stock: 10);

        var result = await _handler.Handle(
            new GetAllProductsQuery(InStockOnly: true), CancellationToken.None);

        result.Should().HaveCount(2);
        result.Should().OnlyContain(p => p.Stock > 0);
    }

    [Fact]
    public async Task Handle_InStockOnly_AllOutOfStock_ReturnsEmpty()
    {
        await SeedProductAsync(stock: 0);
        await SeedProductAsync(stock: 0);

        var result = await _handler.Handle(
            new GetAllProductsQuery(InStockOnly: true), CancellationToken.None);

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_InStockOnly_False_ReturnsAllProducts()
    {
        await SeedProductAsync(stock: 5);
        await SeedProductAsync(stock: 0);

        var result = await _handler.Handle(
            new GetAllProductsQuery(InStockOnly: false), CancellationToken.None);

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task Handle_CombinedFilters_CategoryAndMaxPrice()
    {
        await SeedProductAsync("Cheap Phone",      price: 200m, category: "Electronics");
        await SeedProductAsync("Expensive Laptop", price: 1500m, category: "Electronics");
        await SeedProductAsync("Cheap Shirt",      price: 50m,   category: "Clothing");

        var result = await _handler.Handle(
            new GetAllProductsQuery(Category: "Electronics", MaxPrice: 500m),
            CancellationToken.None);

        result.Should().HaveCount(1);
        result.First().Name.Should().Be("Cheap Phone");
    }

    [Fact]
    public async Task Handle_CombinedFilters_CategoryAndInStock()
    {
        await SeedProductAsync("In Stock Phone",  stock: 5,  category: "Electronics");
        await SeedProductAsync("Out of Stock GPU", stock: 0, category: "Electronics");
        await SeedProductAsync("In Stock Shirt",  stock: 3,  category: "Clothing");

        var result = await _handler.Handle(
            new GetAllProductsQuery(Category: "Electronics", InStockOnly: true),
            CancellationToken.None);

        result.Should().HaveCount(1);
        result.First().Name.Should().Be("In Stock Phone");
    }

    [Fact]
    public async Task Handle_NoFilters_ReturnsAllProducts()
    {
        await SeedProductAsync("A", stock: 0);
        await SeedProductAsync("B", price: 9999m);
        await SeedProductAsync("C", category: "X");

        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        result.Should().HaveCount(3);
    }

    [Fact]
    public async Task Handle_ReturnsDtoNotEntity()
    {
        await SeedProductAsync();

        var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

        result.Should().AllBeOfType<CqrsApp.Models.ProductDto>();
    }
}
