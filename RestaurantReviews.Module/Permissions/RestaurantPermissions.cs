using OrchardCore.Security.Permissions;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestaurantReviews.Module.Permissions
{
    public class RestaurantPermissions : IPermissionProvider
    {
        public static readonly Permission ManageRestaurants = new Permission("ManageRestaurants", "Manage Restaurants");

        public Task<IEnumerable<Permission>> GetPermissionsAsync()
        {
            return Task.FromResult<IEnumerable<Permission>>(new[]
            {
                ManageRestaurants
            });
        }

        public IEnumerable<PermissionStereotype> GetDefaultStereotypes()
        {
            return new[]
            {
                new PermissionStereotype
                {
                    Name = "Administrator",
                    Permissions = new[] { ManageRestaurants }
                }
            };
        }
    }
}
