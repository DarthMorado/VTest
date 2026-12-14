using Microsoft.EntityFrameworkCore;
using VTest.Db.Entities;
using VTest.Db.Repositories.Interfaces;

namespace VTest.Db.Repositories;

public class TagRepository(Database db) : ITagRepository
{
    public Task<List<string>> GetNamesAsync() =>
        db.Tags.OrderBy(t => t.Name).Select(t => t.Name).ToListAsync();

    public async Task<List<TagEntity>> GetOrCreateAsync(IEnumerable<string> names)
    {
        var wanted = names.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var lowered = wanted.Select(n => n.ToLower()).ToList();
        var existing = await db.Tags.Where(t => lowered.Contains(t.Name.ToLower())).ToListAsync();

        return wanted.Select(name =>
        {
            var tag = existing.FirstOrDefault(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (tag is null)
            {
                tag = new TagEntity { Name = name };
                db.Tags.Add(tag);
            }

            return tag;
        }).ToList();
    }
}
