using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.Models;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FarmersController : ControllerBase
    {
        private readonly FarmerDbContext _context;

        public FarmersController(FarmerDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Farmer>>> GetFarmers()
        {
            return await _context.Farmers.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Farmer>> GetFarmer(int id)
        {
            var farmer = await _context.Farmers.FindAsync(id);
            if (farmer == null)
                return NotFound();

            return farmer;
        }

        [HttpPost]
        public async Task<ActionResult<Farmer>> CreateFarmer(Farmer farmer)
        {
            _context.Farmers.Add(farmer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetFarmer),
                new { id = farmer.FarmerId },
                farmer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFarmer(int id, Farmer farmer)
        {
            var existing = await _context.Farmers.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.FarmerName = farmer.FarmerName;
            existing.PhoneNumber = farmer.PhoneNumber;
            existing.Email = farmer.Email;
            existing.Address = farmer.Address;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Farmers.AnyAsync(e => e.FarmerId == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFarmer(int id)
        {
            var farmer = await _context.Farmers.FindAsync(id);
            if (farmer == null)
                return NotFound();

            _context.Farmers.Remove(farmer);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}