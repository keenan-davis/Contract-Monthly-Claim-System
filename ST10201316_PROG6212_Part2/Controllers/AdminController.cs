using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ST10201316_PROG6212_Part2.Models;
using ST10201316_PROG6212_Part2.Services;
using System.Net;

namespace ST10201316_PROG6212_Part2.Controllers
{
    public class AdminController : Controller
    {
        [Authorize(Roles = "Admin")] 
        public IActionResult AdminDashboard()
        {
            return View();
        }
    }
}
