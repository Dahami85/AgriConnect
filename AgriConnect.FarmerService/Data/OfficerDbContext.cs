using Microsoft.EntityFrameworkCore;
using AgriConnect.FarmerService.Models;

namespace AgriConnect.FarmerService.Data
{
    public class OfficerDbContext : DbContext
    {
        public OfficerDbContext(DbContextOptions<OfficerDbContext> options)
            : base(options)
        {
        }

        public DbSet<OfficerAdvisory> OfficerAdvisories { get; set; }
    }
}
