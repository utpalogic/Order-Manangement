using CRUD_application.Data;
using CRUD_application.DTO;
using CRUD_application.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUD_application.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CustomersController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerResponseDto>>> GetAll() =>
            Ok(await _context.Customers
                .Select(c => new CustomerResponseDto(c.Id, c.FullName, c.Email, c.CreatedAt))
                .ToListAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerResponseDto>> GetById(int id)
        {
            var c = await _context.Customers.FindAsync(id);
            if (c is null) return NotFound(new { message = $"Customer {id} not found." });
            return Ok(new CustomerResponseDto(c.Id, c.FullName, c.Email, c.CreatedAt));
        }

        [HttpPost]
        public async Task<ActionResult<CustomerResponseDto>> Create([FromBody] CustomerCreateDto dto)
        {
            var c = new Customer { FullName = dto.FullName, Email = dto.Email };
            _context.Customers.Add(c);
            await _context.SaveChangesAsync();
            var response = new CustomerResponseDto(c.Id, c.FullName, c.Email, c.CreatedAt);
            return CreatedAtAction(nameof(GetById), new { id = c.Id }, response);
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult<CustomerResponseDto>> Update(int id, [FromBody] CustomerUpdateDto dto)
        {
            var c = await _context.Customers.FindAsync(id);
            if (c is null) return NotFound(new { message = $"Customer {id} not found." });
            if (dto.FullName is not null) c.FullName = dto.FullName;
            if (dto.Email is not null) c.Email = dto.Email;
            await _context.SaveChangesAsync();
            return Ok(new CustomerResponseDto(c.Id, c.FullName, c.Email, c.CreatedAt));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var c = await _context.Customers.FindAsync(id);
            if (c is null) return NotFound(new { message = $"Customer {id} not found." });
            _context.Customers.Remove(c);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
