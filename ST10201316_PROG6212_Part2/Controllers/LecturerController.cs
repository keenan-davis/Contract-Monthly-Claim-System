using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ST10201316_PROG6212_Part2.Controllers
{
    public class LecturerController : Controller
    {
        [Authorize(Roles = "Lecturer")] 
                                    
        public IActionResult LecturerDashboard()
        {
            return View();
        }
    }
}
