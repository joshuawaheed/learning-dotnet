using OpenIddict.Lesson03.ConsentScreens.Contexts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;

namespace OpenIddict.Lesson03.ConsentScreens.Controllers;

public class LoginController : Controller
{
    private readonly ApplicationDbContext _db;
    private const string DefaultRedirect = "/Dashboard";

    public LoginController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet("/login")]
    public IActionResult Index(string returnUrl = null)
    {
        // Only default to /Dashboard when no returnUrl parameter was provided
        string rv;
        if (Request.Query.ContainsKey("returnUrl") || Request.Query.ContainsKey("ReturnUrl"))
        {
            rv = returnUrl;
        }
        else
        {
            rv = DefaultRedirect;
        }

        ViewData["ReturnUrl"] = rv;
        return View();
    }

    [HttpPost("/login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(
        string username,
        string password,
        string returnUrl = null,
        bool rememberMe = false)
    {
        // 1. Validate credentials:
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Username == username);

        if (user == null || user.Password != password)
        {
            ModelState.AddModelError("", "Invalid username or password");
            // Preserve returnUrl on redisplay
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // 2. Sign in with cookie auth:
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Name, user.Username),
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = rememberMe });

        // 3. Safely redirect:

        var redirect = string.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl)
            ? DefaultRedirect
            : returnUrl;

        return Redirect(redirect);

        
    }

    [HttpPost("/logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);
        return Redirect("/login");
    }
}
