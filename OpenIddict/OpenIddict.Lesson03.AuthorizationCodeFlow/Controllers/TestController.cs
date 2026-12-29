using Microsoft.AspNetCore.Mvc;

namespace OpenIddict.Lesson03.AuthorizationCodeFlow.Controllers;

public class TestController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Authorize()
    {
        // This endpoint demonstrates how to initiate the authorization flow
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var authorizeUrl = $"{baseUrl}/connect/authorize?" +
            "response_type=code&" +
            "client_id=client-app&" +
            "redirect_uri=https://oauth.pstmn.io/v1/callback&" +
            "scope=profile email&" +
            "state=12345";

        return Redirect(authorizeUrl);
    }
}
