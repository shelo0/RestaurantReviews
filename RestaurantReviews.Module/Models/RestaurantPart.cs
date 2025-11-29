using OrchardCore.ContentManagement;

namespace RestaurantReviews.Module.Models
{
    public class RestaurantPart : ContentPart
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string Description { get; set; }
        public int Rating { get; set; }
        public string PictureUrl { get; set; }
    }
}
