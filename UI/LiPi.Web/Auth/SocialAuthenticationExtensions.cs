using System.Security.Claims;
using LiPi.Config.Configs;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;

namespace LiPi.Web.Auth;

/// <summary>
/// Registers cookie authentication backed by "Sign in with Google", and the
/// authorization policies that limit the Portfolio and Bhagavad Gita pages to
/// their own email allowlists.
/// <para>
/// No user database is involved: Google proves who the visitor is, and the
/// result is kept in an encrypted auth cookie.
/// </para>
/// </summary>
public static class SocialAuthenticationExtensions
{
    /// <summary>Policy name for pages restricted to <see cref="AppConstants.PortfolioAllowedEmails"/>.</summary>
    public const string PortfolioAccessPolicy = "PortfolioAccess";

    /// <summary>Policy name for pages restricted to <see cref="AppConstants.GitaAllowedEmails"/>.</summary>
    public const string GitaAccessPolicy = "GitaAccess";

    /// <summary>
    /// Adds cookie authentication, the Google handler (only when both
    /// <see cref="AppConstants.GoogleClientId"/> and <see cref="AppConstants.GoogleClientSecret"/>
    /// are configured), and the <see cref="PortfolioAccessPolicy"/> and <see cref="GitaAccessPolicy"/>
    /// email-allowlist policies.
    /// </summary>
    public static IServiceCollection AddLiPiSocialAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var authBuilder = services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

                // Lax, not Strict: the browser arrives back from accounts.google.com via a
                // cross-site redirect, and a Strict cookie would be withheld on that hop,
                // sending the user straight back to the login page.
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.ExpireTimeSpan = TimeSpan.FromHours(2);
                options.SlidingExpiration = true;
            });

        var clientId = configuration[AppConstants.GoogleClientId];
        var clientSecret = configuration[AppConstants.GoogleClientSecret];
        if (!string.IsNullOrWhiteSpace(clientId) && !string.IsNullOrWhiteSpace(clientSecret))
        {
            authBuilder.AddGoogle(options =>
            {
                options.ClientId = clientId;
                options.ClientSecret = clientSecret;
            });
        }

        // Each area has its own list, so access to one never implies access to the other.
        var portfolioEmails = ParseAllowedEmails(configuration[AppConstants.PortfolioAllowedEmails]);
        var gitaEmails = ParseAllowedEmails(configuration[AppConstants.GitaAllowedEmails]);
        services.AddAuthorizationBuilder()
            .AddPolicy(PortfolioAccessPolicy, policy => RequireAllowedEmail(policy, portfolioEmails))
            .AddPolicy(GitaAccessPolicy, policy => RequireAllowedEmail(policy, gitaEmails));

        return services;
    }

    private static void RequireAllowedEmail(AuthorizationPolicyBuilder policy, IReadOnlySet<string> allowedEmails)
    {
        policy
            .RequireAuthenticatedUser()
            .RequireAssertion(context => IsAllowedEmail(context.User, allowedEmails));
    }

    /// <summary>
    /// Splits a comma- or semicolon-separated list into a case-insensitive set of emails.
    /// Null or blank input yields an empty set.
    /// </summary>
    public static IReadOnlySet<string> ParseAllowedEmails(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        return value
            .Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// True when the user's email claim is in <paramref name="allowedEmails"/>.
    /// A user without an email claim, or an empty allowlist, is never allowed.
    /// </summary>
    public static bool IsAllowedEmail(ClaimsPrincipal user, IReadOnlySet<string> allowedEmails)
    {
        var email = user.FindFirstValue(ClaimTypes.Email);
        return !string.IsNullOrWhiteSpace(email) && allowedEmails.Contains(email);
    }
}
