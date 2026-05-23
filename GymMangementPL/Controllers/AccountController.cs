using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.AccountViewModels;
using GymMangementDAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymMangementPL.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(IAccountService accountService, SignInManager<ApplicationUser> signInManager)
        {
            _accountService = accountService;
            _signInManager = signInManager;
        }

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var User = _accountService.ValidateUser(model);

            if (User is null)
            {
                ModelState.AddModelError("InvalidLogin", "Invalid Email Or Password.");
                return View(model);
            }

            var result = _signInManager.PasswordSignInAsync(User, model.Password, model.RememberMe, false).Result;

            if (result.IsNotAllowed)
                ModelState.AddModelError("InvalidLogin", "Your Account Is Not Allowed To Log In.");

            if (result.IsLockedOut)
                ModelState.AddModelError("InvalidLogin", "Your Account Is Locked Out.");

            if (result.Succeeded)
                return RedirectToAction("Index", "Home");

            return View(model);
        }

        [HttpPost]
        public ActionResult Logout()
        {
            _signInManager.SignOutAsync().GetAwaiter().GetResult();
            return RedirectToAction("Login", "Account");
        }

        public ActionResult AccessDenied()
        {
            return View();
        }
    }
}
