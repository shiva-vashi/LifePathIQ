using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LiPi.Web.Controllers;

/// <summary>
/// Sign-in with Google, sign-out, and the access-denied page.
/// There is no local password: Google authenticates, and the cookie handler keeps the session.
/// </summary>
public sealed class AccountController : Controller
{
    private const string _defaultRedirect = "/";

    private readonly IAuthenticationSchemeProvider _schemes;

    public AccountController(IAuthenticationSchemeProvider schemes)
    {
        _schemes = schemes;
    }

    /// <summary>Shows the sign-in page. <c>ViewData["GoogleEnabled"]</c> is false when Google isn't configured.</summary>
    [HttpGet]
    public async Task<IActionResult> Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        ViewData["GoogleEnabled"] = await IsGoogleEnabledAsync();
        return View();
    }

    /// <summary>
    /// Starts the Google sign-in round trip. Only local return URLs are honoured,
    /// so the page can't be used as an open redirect.
    /// </summary>
    [HttpPost]
    [EnableRateLimiting("sliding")]
    public async Task<IActionResult> ExternalLogin(string? returnUrl = null)
    {
        if (!await IsGoogleEnabledAsync())
        {
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        var redirectUri = !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : _defaultRedirect;

        return Challenge(new AuthenticationProperties { RedirectUri = redirectUri }, GoogleDefaults.AuthenticationScheme);
    }

    /// <summary>Shown when a signed-in user lacks access, e.g. not on the Portfolio allowlist.</summary>
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    private async Task<bool> IsGoogleEnabledAsync()
    {
        return await _schemes.GetSchemeAsync(GoogleDefaults.AuthenticationScheme) is not null;
    }
}
