using VTest.Db.Entities;

namespace VTest.Models;

public class NoteListViewModel
{
    public required List<NoteEntity> Notes { get; init; }
    public required int Page { get; init; }
    public required int PageCount { get; init; }
}
