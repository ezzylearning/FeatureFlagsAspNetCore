using FeaturesManagementDemo.Data;
using FeaturesManagementDemo.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.FeatureManagement;
using Microsoft.FeatureManagement.Mvc;

namespace FeaturesManagementDemo.Controllers
{
    public class StadiumsController(
        LeagueManagerDbContext dbContext,
        IFeatureManager featureManager) : Controller
    {
        [FeatureGate(ApplicationFeatures.ViewStadiums)]
        public async Task<IActionResult> Index()
        {
            if(await featureManager.IsEnabledAsync(ApplicationFeatures.ViewStadiums))
            {
                return View(await dbContext.Stadiums.ToListAsync());
            }
            else
            {
                return View();
            }            
        }
    }
}
