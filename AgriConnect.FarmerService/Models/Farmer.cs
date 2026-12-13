using System.ComponentModel.DataAnnotations;
namespace AgriConnect.FarmerService.Models
{
    public class Farmer
    {
        public int FarmerId { get; set; }
        [Required]
        public string FarmerName { get; set; } =
            string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string PhoneNumber {  get; set; } = string.Empty;
        public string Address {  get; set; }= string.Empty;
        public DateTime RegisteredDate { get; set; }= DateTime.UtcNow;

    }
}
