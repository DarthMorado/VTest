using VTest.Db.Entities;

namespace VTest.Db.Repositories.Interfaces;

public interface INoteRepository
{
    /// <summary>Returns the note with its tags, or null if it does not exist or belongs to another user.</summary>
    Task<NoteEntity?> GetAsync(int id, int userId);
    void Add(NoteEntity note);
    void Remove(NoteEntity note);
    Task SaveAsync();
}
