using OrchardCore.ContentManagement;
using RestaurantReviews.Module.Models;
using YesSql.Indexes;

namespace RestaurantReviews.Module.Indexes
{
    public class RestaurantPartIndex : MapIndex
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public int Rating { get; set; }
    }

    public class RestaurantPartIndexProvider : IndexProvider<ContentItem>
    {
        public override void Describe(DescribeContext<ContentItem> context)
        {
            context.For<RestaurantPartIndex>()
                .Map(contentItem =>
                {
                    var restaurantPart = contentItem.As<RestaurantPart>();
                    if (restaurantPart == null)
                    {
                        return null;
                    }

                    return new RestaurantPartIndex
                    {
                        Name = restaurantPart.Name,
                        Address = restaurantPart.Address,
                        Rating = restaurantPart.Rating
                    };
                });
        }
    }
}
