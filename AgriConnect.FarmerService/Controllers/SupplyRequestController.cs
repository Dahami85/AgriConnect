using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.FarmerService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SupplyRequestsController : ControllerBase
    {
        private readonly FarmerDbContext _context;

        public SupplyRequestsController(FarmerDbContext context)
        {
            _context = context;
        }

        // GET: api/supplyrequests
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SupplyRequest>>> GetRequests()
        {
            return await _context.SupplyRequests.ToListAsync();
        }

        // GET: api/supplyrequests/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<SupplyRequest>> GetRequest(int id)
        {
            var item = await _context.SupplyRequests.FindAsync(id);
            if (item is null)
            {
                return NotFound();
            }

            return Ok(item);
        }

        // POST: api/supplyrequests
        [HttpPost]
        public async Task<ActionResult<SupplyRequest>> CreateRequest([FromBody] SupplyRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            request.SupplyRequestId = 0;
            if (string.IsNullOrWhiteSpace(request.Unit))
            {
                request.Unit = "kg";
            }
            if (string.IsNullOrWhiteSpace(request.Status))
            {
                request.Status = "Pending";
            }
            if (request.RequestDate == default)
            {
                request.RequestDate = DateTime.UtcNow;
            }

            _context.SupplyRequests.Add(request);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetRequest), new { id = request.SupplyRequestId }, request);
        }

        // PUT: api/supplyrequests/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRequest(int id, [FromBody] SupplyRequest updated)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _context.SupplyRequests.FindAsync(id);
            if (existing is null)
            {
                return NotFound();
            }

            existing.FarmerId = updated.FarmerId;
            existing.SupplyName = updated.SupplyName;
            existing.Description = updated.Description;
            existing.Quantity = updated.Quantity;
            existing.Status = string.IsNullOrWhiteSpace(updated.Status) ? existing.Status : updated.Status;
            if (updated.RequestDate != default)
            {
                existing.RequestDate = updated.RequestDate;
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            var existing = await _context.SupplyRequests.FindAsync(id);
            if (existing is null)
            {
                return NotFound();
            }

            _context.SupplyRequests.Remove(existing);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}