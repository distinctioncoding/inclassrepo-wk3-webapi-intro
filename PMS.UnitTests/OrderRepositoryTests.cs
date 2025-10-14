using System;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using PMS.DataAccess;
using PMS.Models;
using PMS.Respositories;
using PMS.Respositories.Interfaces;

namespace PMS.UnitTests;

public class OrderRepositoryTests : IDisposable
{
    private PMSDbContext _dbContext;
    private IOrderRepository _orderRepository;
    public OrderRepositoryTests()
    {
        var dbOptions = new DbContextOptionsBuilder<PMSDbContext>()
        .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;

        _dbContext = new PMSDbContext(dbOptions);
        _orderRepository = new OrderRepository(_dbContext);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
    }

    [Fact]
    public async Task GetOrderByIdAsync_WhenOrderExists_ShouldReturnOrder()
    {
        //Arrange
        var order = new Order() { OrderId = 1 };
        _dbContext.Orders.Add(order);
        _dbContext.SaveChanges();

        //Act
        var result = await _orderRepository.GetOrderByIdAsync(1);

        //Assert
        result.Should().NotBeNull();
        result.OrderId.Should().Be(1);
    }

    [Fact]
    public async Task GetOrderByIdAsync_WhenOrderExistsWithPaintProducts_ShouldReturnOrderWithPaintProducts()
    {
        //Arrange
        var product1 = new PaintProduct
        {
            Id = 1,
            PaintProductName = "Test 1",
            Description = "Test"
        };

        var product2 = new PaintProduct
        {
            Id = 2,
            PaintProductName = "Test 1",
            Description = "Test"
        };

        var order = new Order
        {
            OrderId = 1,
            PaintProducts = new List<PaintProduct> { product1, product2 }
        };

        _dbContext.Orders.Add(order);
        _dbContext.SaveChanges();

        //Act
        var result = await _orderRepository.GetOrderByIdAsync(1);

        //Assert
        result.Should().NotBeNull();
        result.PaintProducts.Should().HaveCount(2);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetOrderByIdAsync_WhenOrderIdIsZeroOrNegative_ShouldReturnNull(int orderId)
    {
        //Act
        var result = await _orderRepository.GetOrderByIdAsync(orderId);

        //Assert
        result.Should().BeNull();
    }
}
    //GetPaginatedOrderAsync_WhenOrdersExist_ShouldReturnOrderdPaginatedList
