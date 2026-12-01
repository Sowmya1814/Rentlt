
using System.ComponentModel.DataAnnotations;

namespace RentIt.Models
{
    public class ApplicationUser
    {
        public int ApplicationUserId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "Renter";

        [Phone]
        [StringLength(15)]
        public string? PhoneNumber { get; set; }

        [StringLength(500)]
        public string PasswordHash { get; set; } = string.Empty;

        public ICollection<Equipment> OwnedEquipments { get; set; }
            = new List<Equipment>();

        public ICollection<EquipmentFavorite> EquipmentFavorites { get; set; }
            = new List<EquipmentFavorite>();
    }
}
