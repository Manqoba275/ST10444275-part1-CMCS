using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ST10444275_part1.Models;

namespace ST10444275_part1.Controllers
{
   
        public class HomeController : Controller
        {
        public IActionResult Index()
        {
            // For prototype, ill use a query parameter to simulate different roles
            // In a real app, this would come from authentication
            ViewBag.UserRole = HttpContext.Request.Query["role"].ToString() ?? "Lecturer";
            return View();
        }
    }
}