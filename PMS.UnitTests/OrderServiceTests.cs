using System;
using FluentAssertions;
using Moq;
using PMS.Models;
using PMS.Respositories.Interfaces;
using PMS.Services;

namespace PMS.UnitTests;

public class OrderServiceTests
{
    private OrderService _orderService;
    private Mock<IOrderRepository> _mockOrderRepo;
    private Mock<IPaintProductRepository> _mockPaintProductRepo;

    public OrderServiceTests()
    {
        _mockOrderRepo = new Mock<IOrderRepository>();
        _mockPaintProductRepo = new Mock<IPaintProductRepository>();
        _orderService = new OrderService(_mockOrderRepo.Object, _mockPaintProductRepo.Object);
    }

    [Fact]
    public async Task GetOrderByIdAsync_WhenOrderIdValid_ShouldReturnOrder()
    {
        //Arrange
        int orderId = 1;
        Order order = new Order() { OrderId = orderId };
        _mockOrderRepo.Setup(o => o.GetOrderByIdAsync(orderId)).ReturnsAsync(order);

        //Act
        var result = await _orderService.GetOrderByIdAsync(orderId);

        //Assert
        result.Should().NotBeNull();
        result.OrderId.Should().Be(orderId);
        _mockOrderRepo.Verify(m => m.GetOrderByIdAsync(orderId), Times.Once);
    }

    [Fact]
    public async Task GetOrderByIdAsync_WhenOrderIdInvalid_ShouldThrowException()
    {
        //Arrange
        int invalidOrderId = -1;
        _mockOrderRepo.Setup(m => m.GetOrderByIdAsync(invalidOrderId)).ReturnsAsync((Order)null);

        //Act
        var act = async () => await _orderService.GetOrderByIdAsync(invalidOrderId);

        //Assert
        await act.Should().ThrowAsync<KeyNotFoundException>();
        _mockOrderRepo.Verify(m => m.GetOrderByIdAsync(invalidOrderId), Times.Once);
    }

    [Fact]
    public async Task GetPaginatedOrdersAsync_WhenValidParams_ShouldReturnOrders()
    {
        //Arrange
        int pageNumber = 1;
        int pageSize = 5;

        var expectedOrders = new List<Order>
        {
            new Order { OrderId = 1},
            new Order { OrderId = 2},
            new Order { OrderId = 3}
        };

        _mockOrderRepo.Setup(m => m.GetPaginatedOrdersAsync(pageNumber, pageSize)).ReturnsAsync(expectedOrders);

        //Act
        var result = await _orderService.GetPaginatedOrdersAsync(pageNumber, pageSize);

        //Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(expectedOrders.Count);
        _mockOrderRepo.Verify(m => m.GetPaginatedOrdersAsync(pageNumber, pageSize), Times.Once);
    }


}
