namespace VTest.Db.Entities;

public class TagEntity : BaseEntity
{
    public required string Name { get; set; }

    public List<NoteTagEntity> NoteTags { get; set; } = [];
}
