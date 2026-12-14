namespace VTest.Db.Entities;

public class UserEntity : BaseEntity
{
    public required string Username { get; set; }
    public string? Token { get; set; }

    public List<NoteEntity> Notes { get; set; } = [];
}
