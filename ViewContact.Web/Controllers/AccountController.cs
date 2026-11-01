using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ViewContact.Bussiness.Services;
using ViewContact.DataAccess.Entities;
using ViewContact.DataAccess.Repositories;

namespace ViewContact.Web.Controllers;

public class AccountController : Controller
{
    private readonly IAdminAuthService _adminAuthService;
    private readonly IAppUserAuthService _appUserAuthService;
    private readonly IAppUserRepository _appUserRepository;

    public AccountController(
     IAdminAuthService adminAuthService,
     IAppUserAuthService appUserAuthService,
     IAppUserRepository appUserRepository)
    {
        _adminAuthService = adminAuthService;
        _appUserAuthService = appUserAuthService;
        _appUserRepository = appUserRepository;
    }
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            ViewBag.ErrorMessage = "Username and password are required.";
            return View();
        }

        username = username.Trim();

        // Step 1: Check Admin credentials.
        var isAdmin = await _adminAuthService
            .ValidateLoginAsync(username, password);

        // Step 2: Check regular-user credentials if not Admin.
        var isRegularUser = false;
        AppUser? appUser = null;

        if (!isAdmin)
        {
            isRegularUser = await _appUserAuthService
                .ValidateLoginAsync(username, password);

            if (isRegularUser)
            {
                appUser = await _appUserRepository
                    .GetByUsernameAsync(username);

                if (appUser == null)
                {
                    ViewBag.ErrorMessage = "Unable to load your user account.";
                    return View();
                }
            }
        }

        if (!isAdmin && !isRegularUser)
        {
            ViewBag.ErrorMessage = "Invalid username or password.";
            return View();
        }

        // Step 3: Assign the user's role.
        var role = isAdmin ? "Admin" : "User";

        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, username),
        new Claim(ClaimTypes.Role, role)
    };

        // Only regular users receive an AppUserId claim.
        if (appUser != null)
        {
            claims.Add(new Claim("AppUserId", appUser.Id.ToString()));
        }

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        return RedirectToAction("Index", "Contacts");
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Login", "Account");
    }
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            ViewBag.ErrorMessage = "Username and password are required.";
            return View();
        }

        if (password.Length < 8)
        {
            ViewBag.ErrorMessage = "Password must be at least 8 characters.";
            return View();
        }

        var registered = await _appUserAuthService.RegisterAsync(username, password);

        if (!registered)
        {
            ViewBag.ErrorMessage = "Username already exists or registration failed.";
            return View();
        }

        return RedirectToAction("Login");
    }

}
