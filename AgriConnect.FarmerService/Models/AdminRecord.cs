using System.ComponentModel.DataAnnotations;

namespace AgriConnect.FarmerService.Models
{
    public class AdminRecord
    {
        [Key]
        public int AdminId { get; set; }

        [Required]
        [StringLength(120)]
        public string AdminName { get; set; } = string.Empty;

        [Required]
        [StringLength(120)]
        public string ActionTitle { get; set; } = string.Empty;

        [Required]
        [StringLength(120)]
        public string TargetModule { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Remarks { get; set; } = string.Empty;

        [StringLength(50)]
        public string Status { get; set; } = "Approved";
    }
}
