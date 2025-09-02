using ELMSDemoProject.Data;
using ELMSDemoProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ELMSDemoProject.Controllers
{
    public class RegisterController : Controller
    {
        private readonly ApplicationDbContext db;
        public RegisterController(ApplicationDbContext db)
        {
            this.db = db;
            
        }
        // GET: Registration Form
        public IActionResult Registration()
        {
            ViewBag.Departments = new SelectList(db.Departments.ToList(), "DepartmentId", "DepartmentName");
            return View();
        }


        // POST: Register user
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Registration(Users user, string ConfirmPassword)
        {
            try
            {
                // Check if password and confirm password match
                if (user.Password != ConfirmPassword)
                {
                    ViewBag.ConfirmPasswordError = "Password and Confirm Password do not match.";
                    return View(user);
                }

                if (ModelState.IsValid)
                {
                    user.RoleId = 3; // Default role: Employee
                    user.IsActive = 1; // Mark as active

                    db.Users.Add(user);
                    db.SaveChanges();

                    TempData["Success"] = "Registration successful! Redirecting to login page...";
                    return View(); // You may redirect to Login instead using: RedirectToAction("LoginPage", "Login")
                }

                return View(user);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Something went wrong while registering. Please try again.";
                return View(user);
            }
        }

    }
}
