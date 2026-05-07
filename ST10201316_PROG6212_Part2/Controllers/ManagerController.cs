using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ST10201316_PROG6212_Part2.Controllers
{
    public class ManagerController : Controller
    {
        [Authorize(Roles = "Manager")] 
                                        
        public IActionResult ManagerDashboard()
        {
            return View();
        }
    }
}
