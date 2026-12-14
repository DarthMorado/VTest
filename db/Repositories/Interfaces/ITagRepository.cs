using VTest.Db.Entities;

namespace VTest.Db.Repositories.Interfaces;

public interface ITagRepository
{
    Task<List<string>> GetNamesAsync();

    /// <summary>Finds tags by name, ignoring case. Names without a tag get a new one, stored on the next save.</summary>
    Task<List<TagEntity>> GetOrCreateAsync(IEnumerable<string> names);
}
