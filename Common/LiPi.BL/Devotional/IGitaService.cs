using LiPi.Dto.Devotional;

namespace LiPi.BL.Devotional;

public interface IGitaService
{
    Task<GitaChapterViewModel> GetChapterAsync(int chapterNo);
    Task<AddCommentResult> AddCommentAsync(string verseId, string userName, string comment);
}
