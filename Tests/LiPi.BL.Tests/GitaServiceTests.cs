using LiPi.BL.Devotional;
using LiPi.Dto.Devotional;
using LiPi.Sa.BlobStorage;
using LiPi.Sa.TableStorage;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using Shouldly;

namespace LiPi.BL.Tests;

public sealed class GitaServiceTests
{
    private readonly Mock<IBlobStorageService> _blob = new(MockBehavior.Strict);
    private readonly Mock<IGitaCommentRepository> _repo = new(MockBehavior.Strict);
    private readonly IMemoryCache _cache = new MemoryCache(new MemoryCacheOptions());

    private GitaService CreateSut() => new(_blob.Object, _repo.Object, _cache);

    [Fact]
    public async Task GetChapterAsync_Returns_Empty_When_Blob_Missing()
    {
        _blob.Setup(b => b.GetBlobContentAsync(It.IsAny<string>(), It.IsAny<string>()))
             .ReturnsAsync(string.Empty);

        var result = await CreateSut().GetChapterAsync(2);

        result.SelectedChapter.ShouldBe(2);
        result.Verses.ShouldBeEmpty();
        result.AvailableChapters.Count.ShouldBe(18);
    }

    [Fact]
    public async Task GetChapterAsync_Parses_Verses_And_Loads_Comments()
    {
        const string csv =
            "Id,Chapter,Verse,Sanskrit,Translation,Meaning\r\n" +
            "v1,1,1,\"dhrit, rashtra\",Trans1,Meaning1\r\n" +
            "v2,2,1,Sans2,Trans2,Meaning2\r\n";

        _blob.Setup(b => b.GetBlobContentAsync(It.IsAny<string>(), It.IsAny<string>()))
             .ReturnsAsync(csv);
        _repo.Setup(r => r.GetCommentsForVerseAsync("v1"))
             .ReturnsAsync(
             [
                 new GitaCommentEntity { UserName = "Alice", Comment = "Nice", CommentDate = DateTime.UtcNow }
             ]);

        var result = await CreateSut().GetChapterAsync(1);

        result.Verses.Count.ShouldBe(1);
        var verse = result.Verses[0];
        verse.Id.ShouldBe("v1");
        verse.SanskritText.ShouldBe("dhrit, rashtra"); // comma inside quotes preserved
        verse.Comments.Count.ShouldBe(1);
        verse.Comments[0].UserName.ShouldBe("Alice");
    }

    [Fact]
    public async Task GetChapterAsync_CommentsFail_ReturnsVersesWithFlagAndStopsQuerying()
    {
        // Arrange
        const string csv =
            "Id,Chapter,Verse,Sanskrit,Translation,Meaning\r\n" +
            "v1,1,1,S1,T1,M1\r\n" +
            "v2,1,2,S2,T2,M2\r\n" +
            "v3,1,3,S3,T3,M3\r\n";
        _blob.Setup(b => b.GetBlobContentAsync(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(csv);
        _repo.Setup(r => r.GetCommentsForVerseAsync(It.IsAny<string>()))
             .ThrowsAsync(new InvalidOperationException("credential unavailable"));

        // Act
        var result = await CreateSut().GetChapterAsync(1);

        // Assert
        result.Verses.Count.ShouldBe(3);
        result.CommentsUnavailable.ShouldBeTrue();
        result.VersesUnavailable.ShouldBeFalse();
        _repo.Verify(r => r.GetCommentsForVerseAsync(It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task GetChapterAsync_BlobFails_FlagsVersesUnavailableAndDoesNotCacheFailure()
    {
        // Arrange: first download fails, second succeeds
        const string csv = "Id,Chapter,Verse,Sanskrit,Translation,Meaning\r\nv1,4,1,S,T,M\r\n";
        _blob.SetupSequence(b => b.GetBlobContentAsync(It.IsAny<string>(), It.IsAny<string>()))
             .ThrowsAsync(new InvalidOperationException("storage down"))
             .ReturnsAsync(csv);
        _repo.Setup(r => r.GetCommentsForVerseAsync("v1")).ReturnsAsync([]);
        var sut = CreateSut();

        // Act
        var failed = await sut.GetChapterAsync(4);
        var recovered = await sut.GetChapterAsync(4);

        // Assert
        failed.VersesUnavailable.ShouldBeTrue();
        failed.Verses.ShouldBeEmpty();
        failed.AvailableChapters.Count.ShouldBe(18);
        recovered.VersesUnavailable.ShouldBeFalse();
        recovered.Verses.Count.ShouldBe(1);
    }

    [Fact]
    public async Task AddCommentAsync_RepositoryFails_ReturnsFailureWithMessage()
    {
        // Arrange
        _repo.Setup(r => r.AddCommentAsync("v1", "Bob", "Hello"))
             .ThrowsAsync(new InvalidOperationException("storage down"));

        // Act
        var result = await CreateSut().AddCommentAsync("v1", "Bob", "Hello");

        // Assert
        result.Success.ShouldBeFalse();
        result.ErrorMessage.ShouldNotBeNullOrWhiteSpace();
    }

    [Theory]
    [InlineData("", "user", "comment")]
    [InlineData("v1", " ", "comment")]
    [InlineData("v1", "user", "")]
    public async Task AddCommentAsync_Fails_On_Invalid_Input(string verseId, string user, string comment)
    {
        var result = await CreateSut().AddCommentAsync(verseId, user, comment);

        result.Success.ShouldBeFalse();
    }

    [Fact]
    public async Task AddCommentAsync_Trims_And_Persists()
    {
        _repo.Setup(r => r.AddCommentAsync("v1", "Bob", "Hello"))
             .Returns(Task.CompletedTask);

        var result = await CreateSut().AddCommentAsync("v1", "  Bob  ", "  Hello  ");

        result.Success.ShouldBeTrue();
        result.UserName.ShouldBe("Bob");
        result.Comment.ShouldBe("Hello");
        result.FormattedDate.ShouldNotBeNullOrWhiteSpace();
        _repo.Verify(r => r.AddCommentAsync("v1", "Bob", "Hello"), Times.Once);
    }
}
