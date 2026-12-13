using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliesController : ControllerBase
    {
        private readonly SupplierDbContext _context;

        public SuppliesController(SupplierDbContext context)
        {
            _context = context;
        }

        // GET: api/Supplies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SupplyItem>>> GetSupplyItems()
        {
            return await _context.SupplyItems.ToListAsync();
        }

        // GET: api/Supplies/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SupplyItem>> GetSupplyItem(int id)
        {
            var item = await _context.SupplyItems.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return item;
        }

        // POST: api/Supplies
        [HttpPost]
        public async Task<ActionResult<SupplyItem>> CreateSupplyItem(SupplyItem item)
        {
            _context.SupplyItems.Add(item);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSupplyItem), new { id = item.SupplyItemId }, item);
        }

        // PUT: api/Supplies/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSupplyItem(int id, SupplyItem item)
        {
            if (id != item.SupplyItemId)
            {
                return BadRequest();
            }

            _context.Entry(item).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SupplyItemExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Supplies/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSupplyItem(int id)
        {
            var item = await _context.SupplyItems.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            _context.SupplyItems.Remove(item);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SupplyItemExists(int id)
        {
            return _context.SupplyItems.Any(e => e.SupplyItemId == id);
        }
    }
}