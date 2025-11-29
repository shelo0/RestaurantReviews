using Microsoft.AspNetCore.Mvc;
using OrchardCore.ContentManagement;
using RestaurantReviews.Module.Indexes;
using System.Linq;
using System.Threading.Tasks;
using YesSql;

namespace RestaurantReviews.Module.Controllers
{
    public class HomeController : Controller
    {
        private readonly ISession _session;

        public HomeController(ISession session)
        {
            _session = session;
        }

        [Route("/")]
        public async Task<IActionResult> Index(string search, int? minRating)
        {
            var query = _session.Query<ContentItem, RestaurantPartIndex>();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x => x.Name.Contains(search) || x.Address.Contains(search));
            }

            if (minRating.HasValue)
            {
                query = query.Where(x => x.Rating >= minRating.Value);
            }

            var restaurants = await query.ListAsync();

            return View(restaurants);
        }
    }
}
