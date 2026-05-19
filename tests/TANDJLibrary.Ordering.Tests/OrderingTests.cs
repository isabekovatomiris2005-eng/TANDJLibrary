using FluentAssertions;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Moq;
using TANDJLibrary.Ordering.Application.DTOs;
using TANDJLibrary.Ordering.Application.Interfaces;
using TANDJLibrary.Ordering.Application.Services;
using TANDJLibrary.Ordering.Domain.Entities;
using TANDJLibrary.Ordering.Domain.Enums;
using TANDJLibrary.Ordering.Infrastructure.Persistence;
using TANDJLibrary.Shared.Contracts.Events;

namespace TANDJLibrary.Ordering.Tests;

public class OrderDomainTests
{
    [Fact]
    public void OrderLineCalculation_CorrectSubTotal()
    {
        var line = new OrderLine { Price = 10m, Quantity = 3 };
        line.SubTotal.Should().Be(30m);
    }

    [Fact]
    public void Order_CannotPlaceOrder_DuplicateBooks()
    {
        var bookId = Guid.NewGuid();
        var act = () => Order.CreateOrder(Guid.NewGuid(), new[]
        {
            (bookId, 1, 10m),
            (bookId, 2, 10m)
        });
        act.Should().Throw<InvalidOperationException>();
    }
}

public class PlaceOrderTests
{
    [Fact]
    public async Task PlaceOrderCommand_InvalidUserId_Throws()
    {
        var repo = new Mock<IOrderingRepository>();
        var catalog = new Mock<IBookCatalogClient>();
        var publish = new Mock<IPublishEndpoint>();
        var service = new OrderService(repo.Object, catalog.Object, publish.Object);
        var act = () => service.PlaceOrderAsync(Guid.Empty, new PlaceOrderRequest(new[] { new OrderLineRequest(Guid.NewGuid(), 1, 10m) }));
        await act.Should().ThrowAsync<TANDJLibrary.Shared.Exceptions.ValidationException>();
    }

    [Fact]
    public async Task PlaceOrderCommand_ValidOrder_EmitsOrderPlacedEvent()
    {
        var repo = new Mock<IOrderingRepository>();
        repo.Setup(r => r.AddOrderAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        repo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        OrderPlacedEvent? published = null;
        var publish = new Mock<IPublishEndpoint>();
        publish.Setup(p => p.Publish(It.IsAny<OrderPlacedEvent>(), It.IsAny<CancellationToken>()))
            .Callback<OrderPlacedEvent, CancellationToken>((e, _) => published = e)
            .Returns(Task.CompletedTask);

        var catalog = new Mock<IBookCatalogClient>();
        var service = new OrderService(repo.Object, catalog.Object, publish.Object);
        var userId = Guid.NewGuid();
        var bookId = Guid.NewGuid();
        await service.PlaceOrderAsync(userId, new PlaceOrderRequest(new[] { new OrderLineRequest(bookId, 2, 15m) }));

        published.Should().NotBeNull();
        published!.UserId.Should().Be(userId);
        published.BookIds.Should().Contain(bookId);
    }

    [Fact]
    public async Task PlaceOrderCommand_ValidInput_CreatesOrderInDatabase()
    {
        var options = new DbContextOptionsBuilder<OrderingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var ctx = new OrderingDbContext(options);
        var repo = new OrderingRepository(ctx);
        var publish = new Mock<IPublishEndpoint>();
        publish.Setup(p => p.Publish(It.IsAny<object>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var catalog = new Mock<IBookCatalogClient>();
        var service = new OrderService(repo, catalog.Object, publish.Object);

        await service.PlaceOrderAsync(Guid.NewGuid(), new PlaceOrderRequest(new[] { new OrderLineRequest(Guid.NewGuid(), 1, 12m) }));
        (await ctx.Orders.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task GetOrderByIdQuery_ExistingOrder_ReturnsOrderWithLines()
    {
        var options = new DbContextOptionsBuilder<OrderingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var ctx = new OrderingDbContext(options);
        var order = Order.CreateOrder(Guid.NewGuid(), new[] { (Guid.NewGuid(), 1, 10m) });
        ctx.Orders.Add(order);
        await ctx.SaveChangesAsync();

        var repo = new OrderingRepository(ctx);
        var publish = new Mock<IPublishEndpoint>();
        var catalog = new Mock<IBookCatalogClient>();
        var service = new OrderService(repo, catalog.Object, publish.Object);
        var result = await service.GetOrderByIdAsync(order.OrderId);
        result.Lines.Should().HaveCount(1);
    }

    [Fact]
    public async Task InventoryReservedEvent_Success_CompletesOrder()
    {
        var options = new DbContextOptionsBuilder<OrderingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var ctx = new OrderingDbContext(options);
        var order = Order.CreateOrder(Guid.NewGuid(), new[] { (Guid.NewGuid(), 1, 10m) });
        ctx.Orders.Add(order);
        await ctx.SaveChangesAsync();

        var repo = new OrderingRepository(ctx);
        var publish = new Mock<IPublishEndpoint>();
        publish.Setup(p => p.Publish(It.IsAny<object>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var catalog = new Mock<IBookCatalogClient>();
        var service = new OrderService(repo, catalog.Object, publish.Object);

        await service.CompleteOrderAsync(order.OrderId);

        var updated = await ctx.Orders.FindAsync(order.OrderId);
        updated!.Status.Should().Be(OrderStatus.Completed);
    }
}
