using LiPi.BL.Devotional;
using LiPi.Web.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LiPi.Web.Controllers;

[Authorize(Policy = SocialAuthenticationExtensions.GitaAccessPolicy)]
public sealed class DevotionalController : Controller
{
    private readonly IGitaService _gitaService;

    public DevotionalController(IGitaService gitaService)
    {
        _gitaService = gitaService;
    }

    public async Task<IActionResult> BhagavadGita(int chapter = 1)
    {
        var model = await _gitaService.GetChapterAsync(chapter);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(string verseId, string comment, int chapter)
    {
        // The author is the signed-in account, never a client-supplied name.
        var userName = User.Identity?.Name ?? string.Empty;
        var result = await _gitaService.AddCommentAsync(verseId, userName, comment);

        if (Request.Headers.XRequestedWith == "XMLHttpRequest")
        {
            return result.Success
                ? Json(new { success = true, userName = result.UserName, comment = result.Comment, date = result.FormattedDate })
                : Json(new { success = false, message = result.ErrorMessage ?? "Your comment couldn't be posted." });
        }

        return RedirectToAction(nameof(BhagavadGita), new { chapter });
    }
}
