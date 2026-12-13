using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfficerAdvisoriesController : ControllerBase
    {
        private readonly OfficerDbContext _context;

        public OfficerAdvisoriesController(OfficerDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OfficerAdvisory>>> GetAdvisories()
        {
            return await _context.OfficerAdvisories.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OfficerAdvisory>> GetAdvisory(int id)
        {
            var advisory = await _context.OfficerAdvisories.FindAsync(id);
            if (advisory == null) return NotFound();
            return advisory;
        }

        [HttpPost]
        public async Task<ActionResult<OfficerAdvisory>> CreateAdvisory(OfficerAdvisory advisory)
        {
            if (string.IsNullOrWhiteSpace(advisory.Status))
                advisory.Status = "Active";

            _context.OfficerAdvisories.Add(advisory);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAdvisory), new { id = advisory.AdvisoryId }, advisory);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAdvisory(int id, OfficerAdvisory advisory)
        {
            if (id != advisory.AdvisoryId) return BadRequest();

            _context.Entry(advisory).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdvisory(int id)
        {
            var advisory = await _context.OfficerAdvisories.FindAsync(id);
            if (advisory == null) return NotFound();

            _context.OfficerAdvisories.Remove(advisory);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
