
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentIt.Models
{
    public class Booking : IValidatableObject
    {
        public int BookingId { get; set; }

        [Required]
        public int EquipmentId { get; set; }

        [Required]
        public int ApplicationUserId { get; set; }

        [Required]
        [FutureDate]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Range(0, 100000000)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }

        [Range(0, 10000000)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal DepositAmount { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        public Equipment? Equipment { get; set; }

        public ApplicationUser? ApplicationUser { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (EndDate.Date < StartDate.Date)
            {
                yield return new ValidationResult(
                    "End date must be on or after the start date.",
                    new[] { nameof(EndDate) });
            }
        }
    }
}
