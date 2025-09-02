using ELMSDemoProject.Data;
using ELMSDemoProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELMSDemoProject.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext db;
        public LoginController(ApplicationDbContext db)
        {
            this.db = db;            
        }
        //GET
        public IActionResult LoginPage()
        {
            return View();
        }

        //POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LoginPage(Login login)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    

                    var user = db.Users.Include(u => u.Roles).SingleOrDefault(u => u.Email == login.Email && u.Password == login.Password);
                    if (user != null)
                    {
                        // On successful login
                        HttpContext.Session.SetString("IsLoggedIn", "true");
                        HttpContext.Session.SetInt32("UserId", user.UserId);
                        HttpContext.Session.SetInt32("RoleId", user.RoleId);
                        HttpContext.Session.SetString("UserName", user.UserName);
                        HttpContext.Session.SetString("RoleName", user.Roles.RoleName);
                        Console.WriteLine(user.Roles.RoleName);
                        if (user.Roles.RoleName == "Admin")
                        {
                            return RedirectToAction("Dashboard", "Admin");
                            
                        }
                        else if (user.Roles.RoleName == "Manager")
                        {
                            return RedirectToAction("Index", "Manager");
                        }
                        else
                        {
                            return RedirectToAction("GetMyLeaves", "Employee");
                        }
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Invalid email or password";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;

            }
            return View(login);
        }

        public IActionResult Logout()
        {
            // On logout
            HttpContext.Session.Remove("IsLoggedIn");
            //HttpContext.Session.Clear();
            return RedirectToAction("LoginPage");
        }

    }
}
