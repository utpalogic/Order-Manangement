using CRUD_application.Data;
using CRUD_application.DTO;
using CRUD_application.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUD_application.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;
        public OrdersController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderResponseDto>>> GetAll() =>
            Ok(await _context.Orders
                .Select(o => new OrderResponseDto(o.Id, o.CustomerId, o.OrderDate, o.TotalAmount, o.Status))
                .ToListAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderResponseDto>> GetById(int id)
        {
            var o = await _context.Orders.FindAsync(id);
            if (o is null) return NotFound(new { message = $"Order {id} not found." });
            return Ok(new OrderResponseDto(o.Id, o.CustomerId, o.OrderDate, o.TotalAmount, o.Status));
        }

        [HttpGet("customer/{customerId}")]
        public async Task<ActionResult<IEnumerable<OrderResponseDto>>> GetByCustomer(int customerId)
        {
            if (!await _context.Customers.AnyAsync(c => c.Id == customerId))
                return NotFound(new { message = $"Customer {customerId} not found." });

            var orders = await _context.Orders
                .Where(o => o.CustomerId == customerId)
                .Select(o => new OrderResponseDto(o.Id, o.CustomerId, o.OrderDate, o.TotalAmount, o.Status))
                .ToListAsync();
            return Ok(orders);
        }

        [HttpPost]
        public async Task<ActionResult<OrderResponseDto>> Create([FromBody] OrderCreateDto dto)
        {
            if (!await _context.Customers.AnyAsync(c => c.Id == dto.CustomerId))
                return BadRequest(new { message = $"Customer {dto.CustomerId} not found." });

            var o = new Order { CustomerId = dto.CustomerId, TotalAmount = dto.TotalAmount, Status = dto.Status };
            _context.Orders.Add(o);
            await _context.SaveChangesAsync();
            var response = new OrderResponseDto(o.Id, o.CustomerId, o.OrderDate, o.TotalAmount, o.Status);
            return CreatedAtAction(nameof(GetById), new { id = o.Id }, response);
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult<OrderResponseDto>> Update(int id, [FromBody] OrderUpdateDto dto)
        {
            var o = await _context.Orders.FindAsync(id);
            if (o is null) return NotFound(new { message = $"Order {id} not found." });
            if (dto.TotalAmount is not null) o.TotalAmount = dto.TotalAmount.Value;
            if (dto.Status is not null) o.Status = dto.Status;
            await _context.SaveChangesAsync();
            return Ok(new OrderResponseDto(o.Id, o.CustomerId, o.OrderDate, o.TotalAmount, o.Status));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var o = await _context.Orders.FindAsync(id);
            if (o is null) return NotFound(new { message = $"Order {id} not found." });
            _context.Orders.Remove(o);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
