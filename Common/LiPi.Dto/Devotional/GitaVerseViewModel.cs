namespace LiPi.Dto.Devotional;

public class GitaVerseViewModel
{
    public string Id { get; set; } = string.Empty;
    public int ChapterNo { get; set; }
    public int VerseNo { get; set; }
    public string SanskritText { get; set; } = string.Empty;
    public string Translation { get; set; } = string.Empty;
    public string Meaning { get; set; } = string.Empty;
    public List<VerseComment> Comments { get; set; } = [];
}

public class VerseComment
{
    public string UserName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Comment { get; set; } = string.Empty;
}

public class GitaChapterViewModel
{
    public int SelectedChapter { get; set; }
    public List<int> AvailableChapters { get; set; } = [];
    public List<GitaVerseViewModel> Verses { get; set; } = [];

    /// <summary>True when the chapter's verses couldn't be loaded (storage unreachable).</summary>
    public bool VersesUnavailable { get; set; }

    /// <summary>True when comments couldn't be loaded; verses are shown without them.</summary>
    public bool CommentsUnavailable { get; set; }
}
