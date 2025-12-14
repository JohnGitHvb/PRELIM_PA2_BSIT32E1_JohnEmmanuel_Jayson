namespace SampleWishlistCRUDAPI.DTOs
{
    public class CreateWishlistDto
    {
        public string Gift { get; set; } = string.Empty;
        public bool Like { get; set; }
    }
}
