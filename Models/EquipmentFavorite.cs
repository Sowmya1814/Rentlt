namespace RentIt.Models
{
    public class EquipmentFavorite
    {
        public int ApplicationUserId { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }

        public int EquipmentId { get; set; }
        public Equipment? Equipment { get; set; }
    }
}