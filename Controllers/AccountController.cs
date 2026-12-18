using System.Security.Claims;
using GymApp.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymApp.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private const string AdminEmail = "admin@gym.com";
        private static string _adminPassword = "Admin@123";
        private static string? _resetToken;

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.Email.ToLower() != AdminEmail || model.Password != _adminPassword)
            {
                ModelState.AddModelError("", "Wrong email or password");
                return View(model);
            }

            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, "Admin"),
                new Claim(ClaimTypes.Role, "SuperAdmin")
            };

            var identity = new ClaimsIdentity(claims, "GymCookie");
            var properties = new AuthenticationProperties() { IsPersistent = model.RememberMe };

            await HttpContext.SignInAsync("GymCookie", new ClaimsPrincipal(identity), properties);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("GymCookie");
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.Email.ToLower() == AdminEmail)
            {
                _resetToken = Guid.NewGuid().ToString("N");
                var link = Url.Action("ResetPassword", "Account", new { email = model.Email, token = _resetToken }, Request.Scheme);
                Console.WriteLine($"Reset link: {link}");
            }

            return RedirectToAction("CheckYourInbox");
        }

        [HttpGet]
        public IActionResult CheckYourInbox()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            if (_resetToken == null || token != _resetToken)
            {
                TempData["ErrorMessage"] = "This reset link is not valid anymore";
                return RedirectToAction("Login");
            }

            return View(new ResetPasswordViewModel() { Email = email, Token = token });
        }

        [HttpPost]
        public IActionResult ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (_resetToken == null || model.Token != _resetToken)
            {
                TempData["ErrorMessage"] = "This reset link is not valid anymore";
                return RedirectToAction("Login");
            }

            _adminPassword = model.NewPassword;
            _resetToken = null;

            TempData["SuccessMessage"] = "Password changed, you can login now";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
