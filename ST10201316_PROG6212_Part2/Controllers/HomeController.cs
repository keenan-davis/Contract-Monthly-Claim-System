using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ST10201316_PROG6212_Part2.Models;
using ST10201316_PROG6212_Part2.Services;
using System.Diagnostics;
using System.Net;

namespace ST10201316_PROG6212_Part2.Controllers
{
    [Authorize(Roles = "Admin")] 
    public class HomeController : Controller
    {
        private readonly ApiService _apiService;

        public HomeController(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var avengers = await _apiService.GetUserAsync();
            return View(avengers);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(TblUser user)
        {
            await _apiService.CreateUserAsync(user);
            return RedirectToAction("Index");
        }
        // New Delete action
        [HttpPost] // Ensure this is a POST request
        public async Task<IActionResult> Delete(string username)
        {
            try
            {
                await _apiService.DeleteUserAsync(username);
                return RedirectToAction("Index");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Conflict)
            {
                ModelState.AddModelError(string.Empty, "The avenger cannot be deleted because " +
                    "there are contacts associated with this user.");
                var avengers = await _apiService.GetUserAsync();
                return View("Index", avengers); // Return to the Index view with the current list
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An unexpected error occurred while trying " +
                    "to delete the avenger. " + ex.ToString());
                var avengers = await _apiService.GetUserAsync();
                return View("Index", avengers); // Return to the Index view with the current list
            }
        }
    }
}
