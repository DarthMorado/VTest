namespace VTest.Db.Entities;

public class NoteEntity : BaseEntity
{
    public required string Name { get; set; }
    public required string Content { get; set; }

    public int UserId { get; set; }
    public UserEntity User { get; set; } = null!;

    public List<NoteTagEntity> NoteTags { get; set; } = [];
}
