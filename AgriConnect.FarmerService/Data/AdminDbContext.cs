using AgriConnect.FarmerService.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.FarmerService.Data
{
    public class AdminDbContext : DbContext
    {
        public AdminDbContext(DbContextOptions<AdminDbContext> options)
            : base(options)
        {
        }

        public DbSet<AdminRecord> AdminRecords { get; set; }
    }
}
