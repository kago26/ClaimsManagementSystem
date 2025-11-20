using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ClaimsManagementSystem.Models;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace ClaimsManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            _logger.LogInformation("Home/Index accessed - User authenticated: " + User.Identity?.IsAuthenticated);

            if (User.Identity?.IsAuthenticated == true)
            {
                _logger.LogInformation("User roles: " + string.Join(", ", User.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value)));

                if (User.IsInRole(UserRole.Lecturer))
                {
                    _logger.LogInformation("Redirecting lecturer to MyClaims");
                    return RedirectToAction("MyClaims", "Claims");
                }
                else if (User.IsInRole(UserRole.Coordinator) || User.IsInRole(UserRole.Manager))
                {
                    _logger.LogInformation("Redirecting coordinator/manager to Review");
                    return RedirectToAction("Review", "Claims");
                }
            }

            // Show the home page for unauthenticated users
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}