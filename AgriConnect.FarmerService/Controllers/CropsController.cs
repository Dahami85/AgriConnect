using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.Models;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CropsController : ControllerBase
    {
        private readonly FarmerDbContext _context;

        public CropsController(FarmerDbContext context)
        {
            _context = context;
        }

        // GET: api/Crops
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Crop>>> GetCrops()
        {
            return await _context.Crops.ToListAsync();
        }

        // GET: api/Crops/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Crop>> GetCrop(int id)
        {
            var crop = await _context.Crops.FindAsync(id);

            if (crop == null)
                return NotFound();

            return crop;
        }

        // POST: api/Crops
        [HttpPost]
        public async Task<ActionResult<Crop>> CreateCrop(Crop crop)
        {
            _context.Crops.Add(crop);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetCrop),
                new { id = crop.CropId },
                crop);
        }

        // PUT: api/Crops/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCrop(
            int id, Crop crop)
        {
            if (id != crop.CropId)
                return BadRequest();

            _context.Entry(crop).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Crops/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCrop(int id)
        {
            var crop = await _context.Crops.FindAsync(id);

            if (crop == null)
                return NotFound();

            _context.Crops.Remove(crop);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}