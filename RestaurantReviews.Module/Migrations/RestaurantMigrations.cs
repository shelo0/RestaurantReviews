using OrchardCore.ContentManagement.Metadata;
using OrchardCore.ContentManagement.Metadata.Settings;
using OrchardCore.Data.Migration;
using RestaurantReviews.Module.Indexes;
using System.Threading.Tasks;
using YesSql.Sql;

namespace RestaurantReviews.Module.Migrations
{
    public class RestaurantMigrations : DataMigration
    {
        private readonly IContentDefinitionManager _contentDefinitionManager;

        public RestaurantMigrations(IContentDefinitionManager contentDefinitionManager)
        {
            _contentDefinitionManager = contentDefinitionManager;
        }

        public async Task<int> CreateAsync()
        {
            await _contentDefinitionManager.AlterPartDefinitionAsync("RestaurantPart", part => part
                .Attachable()
                .WithDescription("Stores restaurant information")
            );

            return 1;
        }

        public async Task<int> UpdateFrom1Async()
        {
            await _contentDefinitionManager.AlterTypeDefinitionAsync("Restaurant", type => type
                .Creatable()
                .Listable()
                .Draftable()
                .WithPart("TitlePart")
                .WithPart("RestaurantPart")
            );

            return 2;
        }

        public int UpdateFrom2()
        {
            SchemaBuilder.CreateMapIndexTable<RestaurantPartIndex>(table => table
                .Column<string>("Name")
                .Column<string>("Address")
                .Column<int>("Rating")
            );

            return 3;
        }
    }
}
