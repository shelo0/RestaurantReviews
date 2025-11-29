using OrchardCore.ContentManagement.Handlers;
using RestaurantReviews.Module.Models;
using System.Threading.Tasks;

namespace RestaurantReviews.Module.Handlers
{
    public class RestaurantPartHandler : ContentPartHandler<RestaurantPart>
    {
        public override Task UpdatedAsync(UpdateContentContext context, RestaurantPart part)
        {
            context.ContentItem.DisplayText = part.Name;
            return Task.CompletedTask;
        }
    }
}
