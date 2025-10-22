using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyCRMApp.Data;
using MyCRMApp.Models;

namespace MyCRMApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomerController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/customer
        [HttpGet]
        public async Task<ActionResult<ApiResponse>> GetCustomers()
        {
            var customers = await _context.Customers.ToListAsync();
            if (customers.Count == 0)
            {
                return Ok(new ApiResponse
                {
                    Success = true,
                    Message = "No customers found.",
                    Code = 200,
                    Data = null
                });
            }

            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Customers retrieved successfully.",
                Code = 200,
                Data = customers
            });
        }

        // GET: api/customer/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse>> GetCustomer(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return NotFound(new ApiResponse
                {
                    Success = false,
                    Message = $"Customer with ID {id} not found.",
                    Code = 404,
                    Data = null
                });

            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Customer retrieved successfully.",
                Code = 200,
                Data = customer
            });
        }

        // POST: api/customer
        [HttpPost]
        public async Task<ActionResult<ApiResponse>> CreateCustomer([FromBody] CreateCustomerDto dto)
        {
            if (!ModelState.IsValid)
            {
                // Map errors per field
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "Validation failed",
                    Code = 400,
                    Data = errors
                });
            }

            if (await _context.Customers.AnyAsync(c => c.Email == dto.Email))
                return Conflict(new ApiResponse
                {
                    Success = false,
                    Message = $"Email '{dto.Email}' is already registered.",
                    Code = 400,
                    Data = new { Email = new[] { "Email is already registered." } }
                });

            if (await _context.Customers.AnyAsync(c => c.Phone == dto.Phone))
                return Conflict(new ApiResponse
                {
                    Success = false,
                    Message = $"Phone number '{dto.Phone}' is already registered.",
                    Code = 400,
                    Data = new { Phone = new[] { "Phone number is already registered." } }
                });

            var customer = new Customer
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, new ApiResponse
            {
                Success = true,
                Message = "Customer created successfully.",
                Code = 201,
                Data = customer
            });
        }

        // PUT: api/customer/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse>> UpdateCustomer(int id, [FromBody] CreateCustomerDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "Validation failed",
                    Code = 400,
                    Data = errors
                });
            }

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return NotFound(new ApiResponse
                {
                    Success = false,
                    Message = $"Customer with ID {id} not found.",
                    Code = 404,
                    Data = null
                });

            if (await _context.Customers.AnyAsync(c => c.Email == dto.Email && c.Id != id))
                return Conflict(new ApiResponse
                {
                    Success = false,
                    Message = $"Email '{dto.Email}' is already used by another customer.",
                    Code = 400,
                    Data = new { Email = new[] { "Email is already used by another customer." } }
                });

            if (await _context.Customers.AnyAsync(c => c.Phone == dto.Phone && c.Id != id))
                return Conflict(new ApiResponse
                {
                    Success = false,
                    Message = $"Phone '{dto.Phone}' is already used by another customer.",
                    Code = 400,
                    Data = new { Phone = new[] { "Phone number is already used by another customer." } }
                });

            customer.Name = dto.Name;
            customer.Email = dto.Email;
            customer.Phone = dto.Phone;

            await _context.SaveChangesAsync();

            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Customer updated successfully.",
                Code = 200,
                Data = customer
            });
        }

        // DELETE: api/customer/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> DeleteCustomer(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return NotFound(new ApiResponse
                {
                    Success = false,
                    Message = $"Customer with ID {id} not found.",
                    Code = 404,
                    Data = null
                });

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Customer deleted successfully.",
                Code = 200,
                Data = null
            });
        }
    }
}
