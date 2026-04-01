using CRUD_application.Data;
using CRUD_application.DTO;
using CRUD_application.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft
    .EntityFrameworkCore;
namespace CRUD_application.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderItemsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public OrderItemsController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderItemResponseDto>>> GetAll() =>
            Ok(await _context.OrderItems
                .Select(oi => new OrderItemResponseDto(oi.Id, oi.OrderId, oi.ProductName, oi.Quantity, oi.UnitPrice))
                .ToListAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderItemResponseDto>> GetById(int id)
        {
            var oi = await _context.OrderItems.FindAsync(id);
            if (oi is null) return NotFound(new { message = $"OrderItem {id} not found." });
            return Ok(new OrderItemResponseDto(oi.Id, oi.OrderId, oi.ProductName, oi.Quantity, oi.UnitPrice));
        }

        [HttpGet("order/{orderId}")]
        public async Task<ActionResult<IEnumerable<OrderItemResponseDto>>> GetByOrder(int orderId)
        {
            if (!await _context.Orders.AnyAsync(o => o.Id == orderId))
                return NotFound(new { message = $"Order {orderId} not found." });

            var items = await _context.OrderItems
                .Where(oi => oi.OrderId == orderId)
                .Select(oi => new OrderItemResponseDto(oi.Id, oi.OrderId, oi.ProductName, oi.Quantity, oi.UnitPrice))
                .ToListAsync();
            return Ok(items);
        }

        [HttpPost]
        public async Task<ActionResult<OrderItemResponseDto>> Create([FromBody] OrderItemCreateDto dto)
        {
            if (!await _context.Orders.AnyAsync(o => o.Id == dto.OrderId))
                return BadRequest(new { message = $"Order {dto.OrderId} not found." });

            var oi = new OrderItem { OrderId = dto.OrderId, ProductName = dto.ProductName, Quantity = dto.Quantity, UnitPrice = dto.UnitPrice };
            _context.OrderItems.Add(oi);
            await _context.SaveChangesAsync();
            var response = new OrderItemResponseDto(oi.Id, oi.OrderId, oi.ProductName, oi.Quantity, oi.UnitPrice);
            return CreatedAtAction(nameof(GetById), new { id = oi.Id }, response);
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult<OrderItemResponseDto>> Update(int id, [FromBody] OrderItemUpdateDto dto)
        {
            var oi = await _context.OrderItems.FindAsync(id);
            if (oi is null) return NotFound(new { message = $"OrderItem {id} not found." });
            if (dto.ProductName is not null) oi.ProductName = dto.ProductName;
            if (dto.Quantity is not null) oi.Quantity = dto.Quantity.Value;
            if (dto.UnitPrice is not null) oi.UnitPrice = dto.UnitPrice.Value;
            await _context.SaveChangesAsync();
            return Ok(new OrderItemResponseDto(oi.Id, oi.OrderId, oi.ProductName, oi.Quantity, oi.UnitPrice));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var oi = await _context.OrderItems.FindAsync(id);
            if (oi is null) return NotFound(new { message = $"OrderItem {id} not found." });
            _context.OrderItems.Remove(oi);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
