using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using CqrsApp.Features.Products.Commands.CreateProduct;
using Xunit;

namespace CqrsApp.Tests.Products;

public class CreateProductHandlerTests : HandlerTestBase
{
    private readonly CreateProductHandler _handler;

    public CreateProductHandlerTests()
    {
        _handler = new CreateProductHandler(Db);
    }

    private static CreateProductCommand ValidCommand(
        string name        = "Test Product",
        string? desc       = null,
        decimal price      = 99.99m,
        int stock          = 10,
        string? category   = null)
        => new(name, desc, price, stock, category);

    [Fact]
    public async Task Handle_ValidCommand_ReturnsProductDto()
    {
        var result = await _handler.Handle(ValidCommand(), CancellationToken.None);

        result.Should().NotBeNull();
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsPositiveId()
    {
        var result = await _handler.Handle(ValidCommand(), CancellationToken.None);

        result.Id.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsCorrectName()
    {
        var result = await _handler.Handle(ValidCommand("My Product"), CancellationToken.None);

        result.Name.Should().Be("My Product");
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsCorrectPrice()
    {
        var result = await _handler.Handle(ValidCommand(price: 199.99m), CancellationToken.None);

        result.Price.Should().Be(199.99m);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsCorrectStock()
    {
        var result = await _handler.Handle(ValidCommand(stock: 50), CancellationToken.None);

        result.Stock.Should().Be(50);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsCorrectCategory()
    {
        var result = await _handler.Handle(ValidCommand(category: "Electronics"), CancellationToken.None);

        result.Category.Should().Be("Electronics");
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsCorrectDescription()
    {
        var result = await _handler.Handle(ValidCommand(desc: "A fine product"), CancellationToken.None);

        result.Description.Should().Be("A fine product");
    }

    [Fact]
    public async Task Handle_ValidCommand_CreatedAtIsSet()
    {
        var before = DateTime.UtcNow.AddSeconds(-1);

        var result = await _handler.Handle(ValidCommand(), CancellationToken.None);

        result.CreatedAt.Should().BeAfter(before);
    }

    [Fact]
    public async Task Handle_ValidCommand_UpdatedAtIsNull()
    {
        var result = await _handler.Handle(ValidCommand(), CancellationToken.None);

        result.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ValidCommand_ProductIsSavedToDatabase()
    {
        var result = await _handler.Handle(ValidCommand("Saved Product"), CancellationToken.None);

        var inDb = await Db.Products.FindAsync(result.Id);
        inDb.Should().NotBeNull();
    }

    [Fact]
    public async Task Handle_ValidCommand_DatabaseCountIncreases()
    {
        await _handler.Handle(ValidCommand("P1"), CancellationToken.None);
        await _handler.Handle(ValidCommand("P2"), CancellationToken.None);

        var count = await Db.Products.CountAsync();
        count.Should().Be(2);
    }

    [Fact]
    public async Task Handle_ValidCommand_TwoProducts_HaveDifferentIds()
    {
        var r1 = await _handler.Handle(ValidCommand("First"),  CancellationToken.None);
        var r2 = await _handler.Handle(ValidCommand("Second"), CancellationToken.None);

        r1.Id.Should().NotBe(r2.Id);
    }

    [Fact]
    public async Task Handle_ValidCommand_TrimsTitleWhitespace()
    {
        var result = await _handler.Handle(
            ValidCommand("  Trimmed Name  "), CancellationToken.None);

        result.Name.Should().Be("Trimmed Name");
    }

    [Fact]
    public async Task Handle_ValidCommand_TrimsDescriptionWhitespace()
    {
        var result = await _handler.Handle(
            ValidCommand(desc: "  Trimmed Desc  "), CancellationToken.None);

        result.Description.Should().Be("Trimmed Desc");
    }

    [Fact]
    public async Task Handle_ValidCommand_TrimsCategoryWhitespace()
    {
        var result = await _handler.Handle(
            ValidCommand(category: "  Electronics  "), CancellationToken.None);

        result.Category.Should().Be("Electronics");
    }

    [Fact]
    public async Task Handle_NullDescription_ReturnsNullDescription()
    {
        var result = await _handler.Handle(ValidCommand(desc: null), CancellationToken.None);

        result.Description.Should().BeNull();
    }

    [Fact]
    public async Task Handle_NullCategory_ReturnsNullCategory()
    {
        var result = await _handler.Handle(ValidCommand(category: null), CancellationToken.None);

        result.Category.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ZeroStock_Succeeds()
    {
        var result = await _handler.Handle(ValidCommand(stock: 0), CancellationToken.None);

        result.Stock.Should().Be(0);
    }

    [Fact]
    public async Task Handle_LargeStock_Succeeds()
    {
        var result = await _handler.Handle(ValidCommand(stock: 1_000_000), CancellationToken.None);

        result.Stock.Should().Be(1_000_000);
    }

    [Fact]
    public async Task Handle_SmallValidPrice_Succeeds()
    {
        var result = await _handler.Handle(ValidCommand(price: 0.01m), CancellationToken.None);

        result.Price.Should().Be(0.01m);
    }

    [Fact]
    public async Task Handle_LargePrice_Succeeds()
    {
        var result = await _handler.Handle(ValidCommand(price: 999_999.99m), CancellationToken.None);

        result.Price.Should().Be(999_999.99m);
    }

    [Fact]
    public async Task Handle_EmptyName_ThrowsArgumentException()
    {
        var act = () => _handler.Handle(ValidCommand(name: ""), CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task Handle_WhitespaceOnlyName_ThrowsArgumentException()
    {
        var act = () => _handler.Handle(ValidCommand(name: "   "), CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task Handle_ZeroPrice_ThrowsArgumentException()
    {
        var act = () => _handler.Handle(ValidCommand(price: 0m), CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task Handle_NegativePrice_ThrowsArgumentException()
    {
        var act = () => _handler.Handle(ValidCommand(price: -10m), CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task Handle_NegativeStock_ThrowsArgumentException()
    {
        var act = () => _handler.Handle(ValidCommand(stock: -1), CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task Handle_DatabaseContainsCorrectName_AfterCreate()
    {
        var result = await _handler.Handle(ValidCommand("DB Check Name"), CancellationToken.None);

        var inDb = await Db.Products.FindAsync(result.Id);
        inDb!.Name.Should().Be("DB Check Name");
    }

    [Fact]
    public async Task Handle_DatabaseContainsCorrectPrice_AfterCreate()
    {
        var result = await _handler.Handle(ValidCommand(price: 123.45m), CancellationToken.None);

        var inDb = await Db.Products.FindAsync(result.Id);
        inDb!.Price.Should().Be(123.45m);
    }

    [Fact]
    public async Task Handle_ReturnsDtoType()
    {
        var result = await _handler.Handle(ValidCommand(), CancellationToken.None);

        result.Should().BeOfType<CqrsApp.Models.ProductDto>();
    }
}
