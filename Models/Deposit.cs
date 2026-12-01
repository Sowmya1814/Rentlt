
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentIt.Models
{
    public class Deposit
    {
        public int DepositId { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Range(0, 10000000)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        [StringLength(1000)]
        public string? InspectionNotes { get; set; }

        public DateTime? ReturnedAt { get; set; }

        public Booking? Booking { get; set; }
    }
}
