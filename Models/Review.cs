
using System.ComponentModel.DataAnnotations;

namespace RentIt.Models
{
    public class Review
    {
        public int ReviewId { get; set; }

        [Required]
        public int EquipmentId { get; set; }

        [Required]
        public int ApplicationUserId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [StringLength(1000)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Equipment? Equipment { get; set; }

        public ApplicationUser? ApplicationUser { get; set; }
    }
}
        