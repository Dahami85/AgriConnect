using System.ComponentModel.DataAnnotations;
namespace AgriConnect.FarmerService.Models
{
    public class SupplyRequest
    {
        public int SupplyRequestId { get; set; }
        public int FarmerId {  get; set; }
        [Required]
        public string SupplyName { get; set; } = string.Empty;
        public string Description {  get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = "kg";
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Pending";
    }
}
