namespace VTest.Db.Entities;

public class NoteTagEntity : BaseEntity
{
    public int NoteId { get; set; }
    public NoteEntity Note { get; set; } = null!;

    public int TagId { get; set; }
    public TagEntity Tag { get; set; } = null!;
}
