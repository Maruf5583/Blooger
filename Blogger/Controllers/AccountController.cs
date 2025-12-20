using Blogger.Models;
using Blogger.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Blogger.Controllers
{
 
    public class AccountController : Controller
    {

        private readonly SignInManager<Users> _signInManager;
        private readonly UserManager<Users> _userManager;


        public AccountController(UserManager<Users> userManager, SignInManager<Users> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public IActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }


        [HttpPost]

        public async Task<IActionResult> Login(LoginViewModel model)
        {

            if (ModelState.IsValid)
            {

                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);


                if (result.Succeeded)
                {

                    if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl)) {


                        return Redirect(model.ReturnUrl);
                    }

                    return RedirectToAction("Index", "Home");


                }

                else
                {

                    ModelState.AddModelError("", "Email or password is incorrect");
                    return View(model);
                }
            }
            return View(model);
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Register(RegisterViewModel model)
        {

            if (ModelState.IsValid)
            {

                Users users = new Users
                {
                    FullName = model.Name,
                    Email = model.Email,
                    UserName = model.Email,

                };

                var result = await _userManager.CreateAsync(users, model.Password);
                if (result.Succeeded)
                {

                    return RedirectToAction("Login", "Account");


                }

                else
                {
                    foreach (var error in result.Errors)
                    {

                        ModelState.AddModelError("", error.Description);

                    }
                    return View(model);

                }
            }

            return View(model);
        }

        public IActionResult VerifyEmail()
        {
            return View();
        }

        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();  // logout kore dibe

            return RedirectToAction("Login", "Account"); // logout seshe login page e pathabe
        }

        [HttpGet]
        [HttpPost]

        [AllowAnonymous]
        public async Task<IActionResult> IsEmailAddressExists(string Email)
        {
            if (!string.IsNullOrEmpty(Email))
            {
                var account = await _userManager.FindByEmailAsync(Email);
                if (account != null) {

                    return Json($"{Email} is taken by anathor user");

                
                }

                return Json(false);
            }
            return BadRequest();
        }

    }
}
