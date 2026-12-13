using AgriConnect.FarmerService.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.FarmerService.Data
{
    public class SupplierDbContext : DbContext
    {
        public SupplierDbContext(DbContextOptions<SupplierDbContext> options) : base(options)
        {
        }

        public DbSet<SupplyItem> SupplyItems => Set<SupplyItem>();
    }
}
