using Azure;
using Azure.Data.Tables;
using LiPi.Config.Configs;
using LiPi.Logging;

namespace LiPi.Sa.TableStorage;

/// <summary>
/// Azure Table Storage access for Bhagavad Gita verse comments.
/// <para>
/// The constructor makes no network calls, so an unreachable storage account can't fail
/// dependency injection. Callers decide how to degrade: both methods log and rethrow.
/// </para>
/// </summary>
public sealed class GitaCommentRepository : IGitaCommentRepository
{
    // Table creation is idempotent; this only saves a round trip after the first successful write.
    // Static because the repository is scoped: the flag must outlive a single request.
    private static volatile bool _tableEnsured;

    private static void MarkTableEnsured() => _tableEnsured = true;

    private readonly TableClient _tableClient;
    private readonly ILoggingService _loggingService;

    public GitaCommentRepository(TableServiceClient tableServiceClient, ILoggingService loggingService)
    {
        _tableClient = tableServiceClient.GetTableClient(AppConstants.GitaCommentTableName);
        _loggingService = loggingService;
    }

    /// <summary>
    /// Returns the verse's comments, oldest first. A table that doesn't exist yet means no comments.
    /// </summary>
    /// <exception cref="Exception">Storage is unreachable or the query fails (logged before rethrowing).</exception>
    public async Task<List<GitaCommentEntity>> GetCommentsForVerseAsync(string verseId)
    {
        var startTime = DateTime.UtcNow;
        var logRequest = new DbLogRequest($"QueryAsync PartitionKey == {verseId}", RequestType.Database, true)
        {
            StartTime = startTime,
            TableName = AppConstants.GitaCommentTableName,
            QueryParams = new { verseId }
        };
        var comments = new List<GitaCommentEntity>();
        try
        {
            await foreach (var entity in _tableClient.QueryAsync<GitaCommentEntity>(e => e.PartitionKey == verseId))
            {
                comments.Add(entity);
            }

            logRequest.StatusCode = 200;
            await _loggingService.LogDbSuccessAsync<GitaCommentRepository>(nameof(GetCommentsForVerseAsync), logRequest);
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            // Table not created yet: no one has commented.
            logRequest.StatusCode = 404;
            await _loggingService.LogDbSuccessAsync<GitaCommentRepository>(nameof(GetCommentsForVerseAsync), logRequest);
        }
        catch (Exception ex)
        {
            logRequest.IsSuccess = false;
            logRequest.StatusCode = 500;
            await _loggingService.LogDbFailureAsync<GitaCommentRepository>(nameof(GetCommentsForVerseAsync), logRequest, ex);
            throw;
        }

        return comments.OrderBy(c => c.CommentDate).ToList();
    }

    /// <summary>Stores a comment, creating the table on first use.</summary>
    /// <exception cref="Exception">Storage is unreachable or the write fails (logged before rethrowing).</exception>
    public async Task AddCommentAsync(string verseId, string userName, string comment)
    {
        var startTime = DateTime.UtcNow;
        var logRequest = new DbLogRequest($"AddEntityAsync PartitionKey={verseId}", RequestType.Database, true)
        {
            StartTime = startTime,
            TableName = AppConstants.GitaCommentTableName,
            QueryParams = new { verseId, userName }
        };
        var entity = new GitaCommentEntity
        {
            PartitionKey = verseId,
            RowKey = Guid.NewGuid().ToString(),
            UserName = userName,
            Comment = comment,
            CommentDate = DateTime.UtcNow
        };

        try
        {
            if (!_tableEnsured)
            {
                await _tableClient.CreateIfNotExistsAsync();
                MarkTableEnsured();
            }

            await _tableClient.AddEntityAsync(entity);

            logRequest.StatusCode = 204;
            await _loggingService.LogDbSuccessAsync<GitaCommentRepository>(nameof(AddCommentAsync), logRequest);
        }
        catch (Exception ex)
        {
            logRequest.IsSuccess = false;
            logRequest.StatusCode = 500;
            await _loggingService.LogDbFailureAsync<GitaCommentRepository>(nameof(AddCommentAsync), logRequest, ex);
            throw;
        }
    }
}
