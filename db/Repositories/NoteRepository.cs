using Microsoft.EntityFrameworkCore;
using VTest.Db.Entities;
using VTest.Db.Repositories.Interfaces;

namespace VTest.Db.Repositories;

public class NoteRepository(Database db) : INoteRepository
{
    public Task<NoteEntity?> GetAsync(int id, int userId) =>
        db.Notes.Include(n => n.NoteTags).ThenInclude(nt => nt.Tag)
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

    public void Add(NoteEntity note) => db.Notes.Add(note);

    public void Remove(NoteEntity note) => db.Notes.Remove(note);

    public Task SaveAsync() => db.SaveChangesAsync();
}
