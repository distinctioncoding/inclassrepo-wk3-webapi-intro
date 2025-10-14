using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PMS.API.DTOs;
using PMS.DataAccess;
using PMS.Models;
using PMS.Services;
using PMS.Services.Interfaces;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly PMSDbContext _dbContext;
        
        public OrdersController(IOrderService orderService, PMSDbContext dbContext)
        {
            _orderService = orderService;
            _dbContext = dbContext;
        }

        [HttpGet("PaginatedOrders")]
        public async Task<IActionResult> GetPaginatedOrders([FromQuery] int pageNumber, [FromQuery] int pageSize)
        {
            try
            {
                var filteredOrders = await _orderService.GetPaginatedOrdersAsync(pageNumber, pageSize);
                return Ok(filteredOrders);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrderById(int orderId)
        {
            try
            {
                var order = await _orderService.GetOrderByIdAsync(orderId);
                return Ok(order);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("{orderId}/get-order-with-products")]
        public async Task<IActionResult> GetOrderWithProducts(int orderId)
        {
            var order = await _dbContext.Orders
                .Include(o => o.PaintProducts)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
            
            if (order == null)
            {
                return NotFound($"Order with ID {orderId} not found");
            }

            return Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmptyOrder()
        {
            var order = new Order();
            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetOrderById), new { orderId = order.OrderId }, order);
        }

        [HttpPut("{orderId}/attach-products-to-order")]
        public async Task<IActionResult> AttachProductsToOrder(int orderId, [FromBody] AttachPaintProductsToOrderRequest request)
        {
            request.OrderId = orderId;

            var order = await _dbContext.Orders
                .Include(o => o.PaintProducts)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
            {
                return NotFound($"Order {orderId} is not found");
            }

            var attachedProducts = new List<int>();
            var notFoundProducts = new List<int>();

            foreach (var productId in request.PaintProductIds)
            {
                // Check if product is already attached
                if (order.PaintProducts.Any(p => p.Id == productId))
                {
                    continue;
                }

                var product = await _dbContext.PaintProducts.FindAsync(productId);

                if (product == null)
                {
                    notFoundProducts.Add(productId);
                    continue;
                }

                order.PaintProducts.Add(product);
                attachedProducts.Add(productId);
            }

            await _dbContext.SaveChangesAsync();

            return Ok(new { 
                Message = "Products attached successfully",
                AttachedProducts = attachedProducts,
                NotFoundProducts = notFoundProducts
            });
        }
    }
}
