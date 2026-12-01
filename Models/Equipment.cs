
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc;

namespace RentIt.Models
{
    public class Equipment
    {
        public int EquipmentId { get; set; }

        [Required]
        [StringLength(100)]
        [Remote(action: "VerifyEquipmentName",controller: "Equipments",AdditionalFields = nameof(EquipmentId),ErrorMessage = "Equipment name already exists.")]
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
        public Category? Category { get; set; }

        public int? ApplicationUserId { get; set; }
        public ApplicationUser? Owner { get; set; }

        public ICollection<EquipmentFavorite> EquipmentFavorites { get; set; }
            = new List<EquipmentFavorite>();
    }
}
