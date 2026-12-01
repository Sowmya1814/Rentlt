
using System.ComponentModel.DataAnnotations;

namespace RentIt.Models
{
    public class Availability
    {
        public int AvailabilityId { get; set; }

        [Required]
        public int EquipmentId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public bool IsAvailable { get; set; } = true;

        public Equipment? Equipment { get; set; }
    }
}
