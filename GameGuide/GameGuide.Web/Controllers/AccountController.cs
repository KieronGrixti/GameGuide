using GameGuide.Web.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GameGuide.Web.Controllers
{
    public class AccountController : Controller
    {
        private SignInManager<IdentityUser> signInManager;

        public AccountController(SignInManager<IdentityUser> sim)
        {
            this.signInManager = sim;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginRequest loginRequest)
        {
            var result = signInManager.PasswordSignInAsync(
                loginRequest.Email, loginRequest.Password, false, false).Result;

            if (result.Succeeded)
                // Signed in - the session cookie has been created
                return RedirectToAction("New", "GameChecks");
            else
            {
                // Wrong email or password
                ViewBag.ErrorMessage = "Invalid email or password.";
                return View(loginRequest);
            }
        }

        [HttpPost]
        public IActionResult Logout()
        {
            signInManager.SignOutAsync().Wait();
            return RedirectToAction("Login");
        }
    }
}