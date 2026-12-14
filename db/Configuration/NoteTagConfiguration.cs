using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VTest.Db.Entities;

namespace VTest.Db.Configuration;

public class NoteTagConfiguration : IEntityTypeConfiguration<NoteTagEntity>
{
    public void Configure(EntityTypeBuilder<NoteTagEntity> b)
    {
        b.ToTable("NoteTags");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("CNT_Id");
        b.Property(x => x.NoteId).HasColumnName("CNT_NOT_Id");
        b.Property(x => x.TagId).HasColumnName("CNT_NTG_Id");
        b.HasOne(x => x.Note).WithMany(n => n.NoteTags).HasForeignKey(x => x.NoteId);
        b.HasOne(x => x.Tag).WithMany(t => t.NoteTags).HasForeignKey(x => x.TagId);
        // A note can have each tag only once.
        b.HasIndex(x => new { x.NoteId, x.TagId }).IsUnique();
    }
}
