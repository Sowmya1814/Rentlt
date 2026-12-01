
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DepositService.Models
{
    public class Deposit
    {
        public int DepositId { get; set; }

        public int BookingId { get; set; }

        public int CustomerId { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 10000000)]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
