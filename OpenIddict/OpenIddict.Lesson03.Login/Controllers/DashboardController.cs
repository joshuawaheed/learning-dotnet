namespace OpenIddict.Lesson03.Login.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize]
public class DashboardController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public DashboardController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IActionResult> Index()
    {
        // Get the access token from the user's claims
        var accessToken = User.FindFirst("access_token")?.Value;
        var username = User.FindFirst(ClaimTypes.Name)?.Value;

        ViewBag.Username = username;
        ViewBag.AccessToken = accessToken;

        // Make a call to the protected API using the access token
        if (!string.IsNullOrEmpty(accessToken))
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                var response = await client.GetAsync($"{baseUrl}/api/api/protected");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    ViewBag.ApiResponse = content;
                }
                else
                {
                    ViewBag.ApiResponse = $"API call failed: {response.StatusCode}";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ApiResponse = $"Error calling API: {ex.Message}";
            }
        }

        return View();
    }
}
