using System.Linq.Expressions;
using Azure;
using Azure.Data.Tables;
using Azure.Data.Tables.Models;
using LiPi.Logging;
using LiPi.Sa.TableStorage;
using Moq;
using Shouldly;

namespace LiPi.Sa.Tests;

public sealed class GitaCommentRepositoryTests
{
    private static (GitaCommentRepository Repo, Mock<TableClient> Table) CreateRepo()
    {
        var table = new Mock<TableClient>();
        table.Setup(t => t.CreateIfNotExistsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Mock.Of<Response<TableItem>>());

        var serviceClient = new Mock<TableServiceClient>();
        serviceClient.Setup(s => s.GetTableClient(It.IsAny<string>())).Returns(table.Object);

        var logging = new Mock<ILoggingService>();
        return (new GitaCommentRepository(serviceClient.Object, logging.Object), table);
    }

    private static AsyncPageable<GitaCommentEntity> ToPageable(IReadOnlyList<GitaCommentEntity> items)
    {
        var page = Page<GitaCommentEntity>.FromValues(items.ToList(), continuationToken: null, Mock.Of<Response>());
        return AsyncPageable<GitaCommentEntity>.FromPages([page]);
    }

    [Fact]
    public async Task GetCommentsForVerseAsync_Returns_Ordered_Comments()
    {
        var (repo, table) = CreateRepo();
        var comments = new List<GitaCommentEntity>
        {
            new() { PartitionKey = "2.47", RowKey = "b", CommentDate = new DateTime(2024, 2, 1) },
            new() { PartitionKey = "2.47", RowKey = "a", CommentDate = new DateTime(2024, 1, 1) }
        };
        table.Setup(t => t.QueryAsync(
                It.IsAny<Expression<Func<GitaCommentEntity, bool>>>(),
                It.IsAny<int?>(), It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .Returns(ToPageable(comments));

        var result = await repo.GetCommentsForVerseAsync("2.47");

        result.Count.ShouldBe(2);
        result[0].CommentDate.ShouldBeLessThan(result[1].CommentDate);
    }

    [Fact]
    public async Task GetCommentsForVerseAsync_QueryFailure_Rethrows()
    {
        // Arrange
        var (repo, table) = CreateRepo();
        table.Setup(t => t.QueryAsync(
                It.IsAny<Expression<Func<GitaCommentEntity, bool>>>(),
                It.IsAny<int?>(), It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .Throws(new RequestFailedException(500, "boom"));

        // Act + Assert: the service decides how to degrade
        await Should.ThrowAsync<RequestFailedException>(() => repo.GetCommentsForVerseAsync("2.47"));
    }

    [Fact]
    public async Task GetCommentsForVerseAsync_TableNotFound_ReturnsEmpty()
    {
        // Arrange: no comment has ever been posted, so the table doesn't exist yet
        var (repo, table) = CreateRepo();
        table.Setup(t => t.QueryAsync(
                It.IsAny<Expression<Func<GitaCommentEntity, bool>>>(),
                It.IsAny<int?>(), It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .Throws(new RequestFailedException(404, "TableNotFound"));

        // Act
        var result = await repo.GetCommentsForVerseAsync("2.47");

        // Assert
        result.ShouldBeEmpty();
    }

    [Fact]
    public void Constructor_MakesNoStorageCalls()
    {
        // Arrange
        var table = new Mock<TableClient>(MockBehavior.Strict);
        var serviceClient = new Mock<TableServiceClient>();
        serviceClient.Setup(s => s.GetTableClient(It.IsAny<string>())).Returns(table.Object);

        // Act: a strict mock throws if the constructor touches the table (e.g. CreateIfNotExists)
        var repo = new GitaCommentRepository(serviceClient.Object, Mock.Of<ILoggingService>());

        // Assert
        repo.ShouldNotBeNull();
    }

    [Fact]
    public async Task AddCommentAsync_Adds_Entity()
    {
        var (repo, table) = CreateRepo();
        table.Setup(t => t.AddEntityAsync(It.IsAny<GitaCommentEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Mock.Of<Response>());

        await repo.AddCommentAsync("2.47", "arjuna", "great verse");

        table.Verify(t => t.AddEntityAsync(
            It.Is<GitaCommentEntity>(e => e.PartitionKey == "2.47" && e.UserName == "arjuna"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AddCommentAsync_Rethrows_On_Failure()
    {
        var (repo, table) = CreateRepo();
        table.Setup(t => t.AddEntityAsync(It.IsAny<GitaCommentEntity>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new RequestFailedException(500, "boom"));

        await Should.ThrowAsync<RequestFailedException>(() => repo.AddCommentAsync("2.47", "arjuna", "great verse"));
    }
}
