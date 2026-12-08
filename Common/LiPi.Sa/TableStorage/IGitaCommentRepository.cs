namespace LiPi.Sa.TableStorage;

public interface IGitaCommentRepository
{
    Task<List<GitaCommentEntity>> GetCommentsForVerseAsync(string verseId);
    Task AddCommentAsync(string verseId, string userName, string comment);
}
