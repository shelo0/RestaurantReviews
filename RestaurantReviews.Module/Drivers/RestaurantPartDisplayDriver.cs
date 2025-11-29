using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.ContentManagement.Display.Models;
using OrchardCore.DisplayManagement.ModelBinding;
using OrchardCore.DisplayManagement.Views;
using RestaurantReviews.Module.Models;
using RestaurantReviews.Module.ViewModels;
using System.Threading.Tasks;

namespace RestaurantReviews.Module.Drivers
{
    public class RestaurantPartDisplayDriver : ContentPartDisplayDriver<RestaurantPart>
    {
        public override IDisplayResult Display(RestaurantPart part, BuildPartDisplayContext context)
        {
            return Initialize<RestaurantPartViewModel>("RestaurantPart", model =>
            {
                model.Name = part.Name;
                model.Address = part.Address;
                model.Description = part.Description;
                model.Rating = part.Rating;
                model.PictureUrl = part.PictureUrl;
            }).Location("Detail", "Content:5");
        }

        public override IDisplayResult Edit(RestaurantPart part, BuildPartEditorContext context)
        {
            return Initialize<RestaurantPartViewModel>("RestaurantPart_Edit", model =>
            {
                model.Name = part.Name;
                model.Address = part.Address;
                model.Description = part.Description;
                model.Rating = part.Rating;
                model.PictureUrl = part.PictureUrl;
            });
        }

        public override async Task<IDisplayResult> UpdateAsync(RestaurantPart part, IUpdateModel updater)
        {
            var viewModel = new RestaurantPartViewModel();
            await updater.TryUpdateModelAsync(viewModel, Prefix);

            part.Name = viewModel.Name;
            part.Address = viewModel.Address;
            part.Description = viewModel.Description;
            part.Rating = viewModel.Rating;
            part.PictureUrl = viewModel.PictureUrl;

            return Edit(part, null);
        }
    }
}
