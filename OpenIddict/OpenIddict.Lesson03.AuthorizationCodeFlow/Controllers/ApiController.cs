namespace OpenIddict.Lesson03.AuthorizationCodeFlow.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Abstractions;
using OpenIddict.Validation.AspNetCore;

[ApiController]
[Route("api/[controller]")]
public class ApiController : ControllerBase
{
    [HttpGet("protected")]
    [Authorize(AuthenticationSchemes = OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme)]
    public IActionResult GetProtectedData()
    {
        var userId = User.FindFirst(OpenIddictConstants.Claims.Subject)?.Value;
        var username = User.FindFirst(OpenIddictConstants.Claims.Name)?.Value;

        return Ok(new
        {
            message = "This is protected data from the API",
            userId = userId,
            username = username,
            timestamp = DateTime.UtcNow
        });
    }

    [HttpGet("public")]
    public IActionResult GetPublicData()
    {
        return Ok(new
        {
            message = "This is public data from the API",
            timestamp = DateTime.UtcNow
        });
    }
}
