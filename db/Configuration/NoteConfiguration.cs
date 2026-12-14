using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VTest.Db.Entities;

namespace VTest.Db.Configuration;

public class NoteConfiguration : IEntityTypeConfiguration<NoteEntity>
{
    public void Configure(EntityTypeBuilder<NoteEntity> b)
    {
        b.ToTable("Notes");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("NOT_Id");
        b.Property(x => x.Name).HasColumnName("NOT_Name").HasMaxLength(200).IsRequired();
        b.Property(x => x.Content).HasColumnName("NOT_Content").IsRequired();
        b.Property(x => x.UserId).HasColumnName("NOT_USR_Id");
        b.HasOne(x => x.User).WithMany(u => u.Notes).HasForeignKey(x => x.UserId);
    }
}
