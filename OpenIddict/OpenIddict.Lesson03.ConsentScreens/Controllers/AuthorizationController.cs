using OpenIddict.Lesson03.ConsentScreens.Contexts;
using OpenIddict.Lesson03.ConsentScreens.Models;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using System.Security.Claims;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace OpenIddict.Lesson03.ConsentScreens.Controllers;

public class AuthorizationController : Controller
{
    private readonly IOpenIddictApplicationManager _applicationManager;
    private readonly ApplicationDbContext _context;

    public AuthorizationController(IOpenIddictApplicationManager appManager, ApplicationDbContext context)
    {
        _applicationManager = appManager;
        _context = context;
    }

    [HttpGet("~/connect/authorize")]
    [HttpPost("~/connect/authorize")]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Authorize()
    {
        var request = HttpContext.GetOpenIddictServerRequest()
            ?? throw new InvalidOperationException("OpenID Connect request cannot be retrieved.");

        if (!User.Identity.IsAuthenticated)
        {
            var properties = new AuthenticationProperties
            {
                RedirectUri = Request.PathBase + Request.Path + QueryString.Create(
                    Request.HasFormContentType ? Request.Form.ToList() : Request.Query.ToList())
            };
            return Challenge(properties, CookieAuthenticationDefaults.AuthenticationScheme);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
            return Forbid();

        var consentParam = Request.Query["consent"].ToString();

        if (consentParam == "deny")
        {
            return Forbid(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }

        if (consentParam == "accept")
        {
            var scopes = string.Join(" ", request.GetScopes());
            var consentExists = await _context.ConsentGrants.AnyAsync(cg =>
                cg.UserId == user.Id &&
                cg.ClientId == request.ClientId &&
                cg.Scopes == scopes);

            if (!consentExists)
            {
                _context.ConsentGrants.Add(new ConsentGrant
                {
                    UserId = user.Id,
                    ClientId = request.ClientId,
                    Scopes = scopes
                });
                await _context.SaveChangesAsync();
            }

            var identity = new ClaimsIdentity(
                TokenValidationParameters.DefaultAuthenticationType,
                Claims.Name,
                Claims.Role);

            identity.SetClaim(Claims.Subject, user.Id)
                    .SetClaim(Claims.Name, user.Username)
                    .SetScopes(request.GetScopes());

            return SignIn(new ClaimsPrincipal(identity), OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }

        var requestedScopes = string.Join(" ", request.GetScopes());
        var alreadyConsented = await _context.ConsentGrants.AnyAsync(cg =>
            cg.UserId == user.Id &&
            cg.ClientId == request.ClientId &&
            cg.Scopes == requestedScopes);

        if (!alreadyConsented)
        {
            var application = await _applicationManager.FindByClientIdAsync(request.ClientId);
            var displayName = await _applicationManager.GetDisplayNameAsync(application);

            var vm = new ConsentViewModel
            {
                ApplicationName = displayName,
                Scope = requestedScopes,
                ClientId = request.ClientId,
                RedirectUri = request.RedirectUri,
                ResponseType = request.ResponseType,
                State = request.State,
                CodeChallenge = request.CodeChallenge,
                CodeChallengeMethod = request.CodeChallengeMethod,
            };

            return View("Consent", vm);
        }

        var identity2 = new ClaimsIdentity(
            TokenValidationParameters.DefaultAuthenticationType,
            Claims.Name,
            Claims.Role);

        identity2.SetClaim(Claims.Subject, user.Id)
                 .SetClaim(Claims.Name, user.Username)
                 .SetScopes(request.GetScopes());

        return SignIn(new ClaimsPrincipal(identity2), OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

    [HttpPost("~/connect/authorize/accept")]
    [ValidateAntiForgeryToken]
    public IActionResult Accept(
        [FromForm] string client_id,
        [FromForm] string redirect_uri,
        [FromForm] string scope,
        [FromForm] string response_type,
        [FromForm] string state,
        [FromForm] string code_challenge,
        [FromForm] string code_challenge_method)
    {
        var parameters = new Dictionary<string, string>
        {
            ["client_id"] = client_id,
            ["redirect_uri"] = redirect_uri,
            ["scope"] = scope,
            ["response_type"] = response_type,
            ["state"] = state,
            ["code_challenge"] = code_challenge,
            ["code_challenge_method"] = code_challenge_method,
            ["consent"] = "accept"
        };

        var url = QueryHelpers.AddQueryString("/connect/authorize", parameters);
        return Redirect(url);
    }

    [HttpPost("~/connect/authorize/deny")]
    [ValidateAntiForgeryToken]
    public IActionResult Deny(
        [FromForm] string client_id,
        [FromForm] string redirect_uri,
        [FromForm] string scope,
        [FromForm] string response_type,
        [FromForm] string state,
        [FromForm] string code_challenge,
        [FromForm] string code_challenge_method)
    {
        var parameters = new Dictionary<string, string>
        {
            ["client_id"] = client_id,
            ["redirect_uri"] = redirect_uri,
            ["scope"] = scope,
            ["response_type"] = response_type,
            ["state"] = state,
            ["code_challenge"] = code_challenge,
            ["code_challenge_method"] = code_challenge_method,
            ["consent"] = "deny"
        };

        var url = QueryHelpers.AddQueryString("/connect/authorize", parameters);
        return Redirect(url);
    }
}
