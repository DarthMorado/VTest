using VTest.Db.Entities;

namespace VTest.Db.Repositories.Interfaces;

public interface INoteRepository
{
    /// <summary>Returns the note with its tags, or null if it does not exist or belongs to another user.</summary>
    Task<NoteEntity?> GetAsync(int id, int userId);

    Task<int> CountAsync(int userId);

    /// <summary>Returns one page of the user's notes with their tags, newest first. Pages start at 1.</summary>
    Task<List<NoteEntity>> GetPageAsync(int userId, int page, int pageSize);

    void Add(NoteEntity note);
    void Remove(NoteEntity note);
    Task SaveAsync();
}
