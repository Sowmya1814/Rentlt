
using System.ComponentModel.DataAnnotations;

namespace RentIt.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        public ICollection<Equipment> Equipments { get; set; }
            = new List<Equipment>();
    }
}
