using Microsoft.AspNetCore.Mvc;
using ST10444275_part1.Models;
namespace ST10444275_part1.Controllers
{
    public class LoginController : Controller

    {
            // GET: /Login (This will be the start page)
            public IActionResult Index()
        {
            return View();
        }

            // POST: /Login/Authenticate
            [HttpPost]
            public IActionResult Authenticate(LoginModel model)
            {
                // For prototype purposes only - hardcoded credentials
                // In a real application, this would validate against a database

                if (model.UserRole == "Lecturer" && model.Username == "lecturer" && model.Password == "password")
                {
                    // Redirect to the main system as Lecturer
                    return RedirectToAction("Index", "Home");
                }
                else if (model.UserRole == "Coordinator" && model.Username == "coordinator" && model.Password == "password")
                {
                    // Redirect to the main system as Coordinator
                    return RedirectToAction("Index", "Home");
                }
                else if (model.UserRole == "Manager" && model.Username == "manager" && model.Password == "password")
                {
                    // Redirect to the main system as Manager
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    // Invalid login
                    ViewBag.ErrorMessage = "Invalid username, password, or role selection";
                    return View("Index", model);
                }
            }

            // GET: /Login/Logout
            public IActionResult Logout()
            {
                // For prototype, just redirect back to login
                return RedirectToAction("Index");
            }
        }
    }