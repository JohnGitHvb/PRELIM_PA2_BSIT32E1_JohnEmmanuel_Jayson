namespace SampleWishlistCRUDAPI.Models
{
    public class WishlistItem
    {
        public int Id { get; set; }
        public string Gift { get; set; } = string.Empty;
        public bool Like { get; set; }
    }
}
