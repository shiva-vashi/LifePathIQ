using System.Globalization;
using LiPi.Dto.Devotional;
using LiPi.Sa.BlobStorage;
using LiPi.Sa.TableStorage;
using Microsoft.Extensions.Caching.Memory;

namespace LiPi.BL.Devotional;

public sealed class GitaService : IGitaService
{
    private const string _containerName = "app-logs";
    private const string _csvBlobPathPrefix = "AppConfigs/devotional/bhagavad-gita/bhagavad_gita_chapter_";

    private readonly IBlobStorageService _blobStorageService;
    private readonly IGitaCommentRepository _commentRepository;
    private readonly IMemoryCache _cache;

    public GitaService(IBlobStorageService blobStorageService, IGitaCommentRepository commentRepository, IMemoryCache cache)
    {
        _blobStorageService = blobStorageService;
        _commentRepository = commentRepository;
        _cache = cache;
    }

    public async Task<GitaChapterViewModel> GetChapterAsync(int chapterNo)
    {
        var cacheKey = $"gita-chapter-{chapterNo}";
        string csvContent;
        try
        {
            // A failed download throws out of the factory, so nothing is cached and the next
            // request retries instead of serving an empty chapter for 30 minutes.
            csvContent = await _cache.GetOrCreateAsync(cacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
                var blobPath = $"{_csvBlobPathPrefix}{chapterNo}.csv";
                return await _blobStorageService.GetBlobContentAsync(_containerName, blobPath) ?? string.Empty;
            }) ?? string.Empty;
        }
        catch (Exception)
        {
            // Already logged by the blob service; show the page with a notice instead of a 500.
            return new GitaChapterViewModel
            {
                SelectedChapter = chapterNo,
                AvailableChapters = Enumerable.Range(1, 18).ToList(),
                Verses = [],
                VersesUnavailable = true
            };
        }

        if (string.IsNullOrWhiteSpace(csvContent))
        {
            return new GitaChapterViewModel
            {
                SelectedChapter = chapterNo,
                AvailableChapters = Enumerable.Range(1, 18).ToList(),
                Verses = []
            };
        }

        var csvLines = csvContent.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);

        var verses = GetVersesByChapter(csvLines, chapterNo);

        var commentsUnavailable = false;
        foreach (var verse in verses)
        {
            List<GitaCommentEntity> entities;
            try
            {
                entities = await _commentRepository.GetCommentsForVerseAsync(verse.Id);
            }
            catch (Exception)
            {
                // Already logged by the repository. Stop after the first failure: every further
                // call would hit the same outage (and the same credential timeout) once per verse.
                commentsUnavailable = true;
                break;
            }

            verse.Comments = entities.Select(e => new VerseComment
            {
                UserName = e.UserName,
                Comment = e.Comment,
                Date = e.CommentDate
            }).ToList();
        }

        return new GitaChapterViewModel
        {
            SelectedChapter = chapterNo,
            AvailableChapters = Enumerable.Range(1, 18).ToList(),
            Verses = verses,
            CommentsUnavailable = commentsUnavailable
        };
    }

    public async Task<AddCommentResult> AddCommentAsync(string verseId, string userName, string comment)
    {
        if (string.IsNullOrWhiteSpace(verseId) || string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(comment))
        {
            return new AddCommentResult { Success = false };
        }

        var trimmedUserName = userName.Trim();
        var trimmedComment = comment.Trim();

        try
        {
            await _commentRepository.AddCommentAsync(verseId, trimmedUserName, trimmedComment);
        }
        catch (Exception)
        {
            // Already logged by the repository.
            return new AddCommentResult
            {
                Success = false,
                ErrorMessage = "Comments are unavailable right now. Please try again later."
            };
        }

        return new AddCommentResult
        {
            Success = true,
            UserName = trimmedUserName,
            Comment = trimmedComment,
            FormattedDate = DateTime.Now.ToString("MMM dd, yyyy HH:mm", CultureInfo.InvariantCulture)
        };
    }

    private static List<int> GetAvailableChapters(string[] csvLines)
    {
        var chapters = new HashSet<int>();
        foreach (var line in csvLines.Skip(1))
        {
            var fields = ParseCsvLine(line);
            if (fields.Length >= 3 && int.TryParse(fields[1], out var chapter))
            {
                chapters.Add(chapter);
            }
        }
        return [.. chapters.Order()];
    }

    private static List<GitaVerseViewModel> GetVersesByChapter(string[] csvLines, int chapterNo)
    {
        var verses = new List<GitaVerseViewModel>();
        foreach (var line in csvLines.Skip(1))
        {
            var fields = ParseCsvLine(line);
            if (fields.Length >= 6 && int.TryParse(fields[1], out var chapter) && chapter == chapterNo)
            {
                verses.Add(new GitaVerseViewModel
                {
                    Id = fields[0],
                    ChapterNo = chapter,
                    VerseNo = int.Parse(fields[2], CultureInfo.InvariantCulture),
                    SanskritText = fields[3],
                    Translation = fields[4],
                    Meaning = fields[5]
                });
            }
        }
        return verses;
    }

    private static string[] ParseCsvLine(string line)
    {
        var fields = new List<string>();
        var current = "";
        var inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (line[i] == ',' && !inQuotes)
            {
                fields.Add(current);
                current = "";
            }
            else
            {
                current += line[i];
            }
        }
        fields.Add(current);
        return [.. fields];
    }
}
