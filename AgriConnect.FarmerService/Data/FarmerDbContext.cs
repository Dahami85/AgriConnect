using Microsoft.EntityFrameworkCore;
using AgriConnect.FarmerService.Models;
namespace AgriConnect.FarmerService.Data
{
    public class FarmerDbContext:DbContext
    {
        public FarmerDbContext(DbContextOptions<FarmerDbContext>options)
            :base(options)
            {
        }
        public DbSet<Farmer> Farmers {  get; set; }
        public DbSet<Crop> Crops {  get; set; }
        public DbSet<SupplyRequest>SupplyRequests { get; set; }
        public DbSet<Order>Orders { get; set; }


    }
}
