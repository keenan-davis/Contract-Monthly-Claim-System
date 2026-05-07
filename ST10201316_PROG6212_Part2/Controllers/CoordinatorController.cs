using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ST10201316_PROG6212_Part2.Controllers
{
    public class CoordinatorController : Controller
    {
        [Authorize(Roles = "Coordinator")] 
        public IActionResult CoordinatorDashboard()
        {
            return View();
        }
    }
}
