
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ListingService.Models
{
    public class Equipment
    {
        public int EquipmentId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Range(1, 1000000)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal DailyRate { get; set; }

        [Range(0, 10000000)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal DepositAmount { get; set; }

        [Required]
        [StringLength(250)]
        public string ImageUrl { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;

        public int CategoryId { get; set; }
    }
}
