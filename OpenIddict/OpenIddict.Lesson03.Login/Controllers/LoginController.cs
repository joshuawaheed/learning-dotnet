namespace OpenIddict.Lesson03.Login.Controllers;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Lesson03.Login.Contexts;
using System.Security.Claims;
using System.Text.Json;

public class LoginController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public LoginController(ApplicationDbContext context, IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(string username, string password, bool rememberMe = false)
    {
        try
        {
            // Make token request to OpenIddict authorization server
            var tokenResponse = await RequestTokenAsync(username, password);
            
            if (tokenResponse.IsSuccessStatusCode)
            {
                var tokenContent = await tokenResponse.Content.ReadAsStringAsync();
                var tokenData = JsonSerializer.Deserialize<JsonElement>(tokenContent);
                
                if (tokenData.TryGetProperty("access_token", out var accessTokenElement))
                {
                    var accessToken = accessTokenElement.GetString();
                    
                    if (!string.IsNullOrEmpty(accessToken))
                    {
                        // Create claims from the access token (in a real app, you'd validate the token)
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.Name, username ?? string.Empty),
                            new Claim("access_token", accessToken)
                        };

                        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var principal = new ClaimsPrincipal(identity);

                        await HttpContext.SignInAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme,
                            principal,
                            new AuthenticationProperties
                            {
                                IsPersistent = rememberMe,
                                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(20)
                            });

                        return RedirectToAction("Index", "Dashboard");
                    }
                }
            }
            else
            {
                var errorContent = await tokenResponse.Content.ReadAsStringAsync();
                var errorData = JsonSerializer.Deserialize<JsonElement>(errorContent);
                
                if (errorData.TryGetProperty("error_description", out var errorDescElement))
                {
                    var errorMessage = errorDescElement.GetString();
                    ModelState.AddModelError(string.Empty, errorMessage ?? "Authentication failed");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Authentication failed. Please check your credentials.");
                }
            }
        }
        catch
        {
            ModelState.AddModelError(string.Empty, "An error occurred during authentication. Please try again.");
        }

        return View();
    }

    private async Task<HttpResponseMessage> RequestTokenAsync(string username, string password)
    {
        var client = _httpClientFactory.CreateClient();
        
        var tokenRequest = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("grant_type", "password"),
            new KeyValuePair<string, string>("username", username),
            new KeyValuePair<string, string>("password", password),
            new KeyValuePair<string, string>("scope", ""), // Empty scope for testing
            new KeyValuePair<string, string>("client_id", "client-app"),
            new KeyValuePair<string, string>("client_secret", "client-secret")
        });

        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        return await client.PostAsync($"{baseUrl}/connect/token", tokenRequest);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Login");
    }
}