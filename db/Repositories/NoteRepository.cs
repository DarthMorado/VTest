using Microsoft.EntityFrameworkCore;
using VTest.Db.Entities;
using VTest.Db.Repositories.Interfaces;

namespace VTest.Db.Repositories;

public class NoteRepository(Database db) : INoteRepository
{
    public Task<NoteEntity?> GetAsync(int id, int userId) =>
        db.Notes.Include(n => n.NoteTags).ThenInclude(nt => nt.Tag)
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

    public Task<int> CountAsync(int userId) => db.Notes.CountAsync(n => n.UserId == userId);

    public Task<List<NoteEntity>> GetPageAsync(int userId, int page, int pageSize) =>
        db.Notes.AsNoTracking()
            .Include(n => n.NoteTags).ThenInclude(nt => nt.Tag)
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

    public void Add(NoteEntity note) => db.Notes.Add(note);

    public void Remove(NoteEntity note) => db.Notes.Remove(note);

    public Task SaveAsync() => db.SaveChangesAsync();
}
