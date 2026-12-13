using System.ComponentModel.DataAnnotations;
namespace AgriConnect.FarmerService.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CropId { get; set; }
        public decimal Quantity { get; set; }
        public int FarmerId { get; set; }
        public int SupplyRequestId { get; set; }
        public int SupplierId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Pending";
        public string DeliveryStatus { get; set; } = "Not Dispatched";
    }
}
