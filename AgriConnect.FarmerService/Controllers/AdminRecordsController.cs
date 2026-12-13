using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminRecordsController : ControllerBase
    {
        private readonly AdminDbContext _context;

        public AdminRecordsController(AdminDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AdminRecord>>> GetAdminRecords()
        {
            return await _context.AdminRecords.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AdminRecord>> GetAdminRecord(int id)
        {
            var record = await _context.AdminRecords.FindAsync(id);
            if (record == null) return NotFound();
            return record;
        }

        [HttpPost]
        public async Task<ActionResult<AdminRecord>> CreateAdminRecord(AdminRecord record)
        {
            if (string.IsNullOrWhiteSpace(record.Status))
                record.Status = "Approved";

            _context.AdminRecords.Add(record);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAdminRecord), new { id = record.AdminId }, record);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAdminRecord(int id, AdminRecord record)
        {
            if (id != record.AdminId) return BadRequest();

            _context.Entry(record).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdminRecord(int id)
        {
            var record = await _context.AdminRecords.FindAsync(id);
            if (record == null) return NotFound();

            _context.AdminRecords.Remove(record);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
