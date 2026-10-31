using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.MVC.Controllers;
using GymManagmentSystem.PLL.Services.Account.AccountViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.PL.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _UserManager;
    private readonly SignInManager<ApplicationUser> _SignInManager;
    private ILogger<AccountController> _Logger;

    public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ILogger<AccountController> logger)
    {
        _UserManager = userManager;
        _SignInManager = signInManager;
        _Logger = logger;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if(!ModelState.IsValid) return View(model);
        var user = await _UserManager.FindByEmailAsync(model.Email);
        if(user == null)
        {
            ModelState.AddModelError("InvalidLogin", "Invalid Email");
            return View(model);
        }
        var result = await _SignInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, false);
        if (result.Succeeded)
        {
            _Logger.LogInformation("Login Is Successfully");
            return RedirectToAction(nameof(HomeController.Index),"Home");
        }
        else if (result.IsLockedOut)
        {
            _Logger.LogWarning("User Locked Out");
            ModelState.AddModelError("InvalidLogin", "This Account is Locked ");
            return View(model);
        }
        else
        {
            ModelState.AddModelError("InvalidLogin", "Invalid Password");
            return View(model);
        }
    }
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _SignInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }
    public IActionResult AccessDenied()
    {
        return View();
    }
}
