using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ST10201316_PROG6212_Part2.Models;
using ST10201316_PROG6212_Part2.Services;
using System.Text.Json;

namespace ST10201316_PROG6212_Part2.Controllers
{
    public class AdminRightsController : Controller
    {
        private readonly ApiService _apiService; // Declare ApiService

        // Inject ApiService via constructor
        public AdminRightsController(ApiService apiService)
        {
            _apiService = apiService;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var users = await _apiService.GetUserAsync();
            return View(users ?? new List<TblUser>()); // Return an empty list if null
        }
    }
}
