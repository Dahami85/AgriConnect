using System.ComponentModel.DataAnnotations;
namespace AgriConnect.FarmerService.Models
{
    public class Crop
    {
        public int CropId { get; set; }
        public int FarmerId { get; set; }
        [Required]
        public string CropName { get; set; } = string.Empty;
        public string Description { get; set; }= string.Empty;
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = "kg";
        public DateTime ExpectedDate { get; set; }
        public string Status { get; set; } = "Available";


    }
}
