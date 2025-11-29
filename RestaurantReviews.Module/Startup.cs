using Microsoft.Extensions.DependencyInjection;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.ContentManagement.Handlers;
using OrchardCore.Data.Migration;
using OrchardCore.Modules;
using OrchardCore.Security.Permissions;
using RestaurantReviews.Module.Drivers;
using RestaurantReviews.Module.Handlers;
using RestaurantReviews.Module.Indexes;
using RestaurantReviews.Module.Models;
using RestaurantReviews.Module.Migrations;
using RestaurantReviews.Module.Permissions;
using YesSql.Indexes;

namespace RestaurantReviews.Module
{
    public class Startup : StartupBase
    {
        public override void ConfigureServices(IServiceCollection services)
        {
            services.AddContentPart<RestaurantPart>()
                .UseDisplayDriver<RestaurantPartDisplayDriver>()
                .AddHandler<RestaurantPartHandler>();
            services.AddScoped<IDataMigration, RestaurantMigrations>();
            services.AddSingleton<IIndexProvider, RestaurantPartIndexProvider>();
            services.AddScoped<IPermissionProvider, RestaurantPermissions>();
        }
    }
}
