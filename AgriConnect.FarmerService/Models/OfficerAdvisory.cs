using System.ComponentModel.DataAnnotations;

namespace AgriConnect.FarmerService.Models
{
    public class OfficerAdvisory
    {
        [Key]
        public int AdvisoryId { get; set; }

        [Required]
        [StringLength(120)]
        public string OfficerName { get; set; } = string.Empty;

        [Required]
        [StringLength(120)]
        public string Region { get; set; } = string.Empty;

        [Required]
        [StringLength(120)]
        public string CropType { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string AdvisoryNotes { get; set; } = string.Empty;

        [StringLength(50)]
        public string Status { get; set; } = "Active";
    }
}