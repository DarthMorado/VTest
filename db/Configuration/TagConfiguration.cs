using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VTest.Db.Entities;

namespace VTest.Db.Configuration;

public class TagConfiguration : IEntityTypeConfiguration<TagEntity>
{
    public void Configure(EntityTypeBuilder<TagEntity> b)
    {
        b.ToTable("Tags");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("NTG_Id");
        b.Property(x => x.Name).HasColumnName("NTG_Name").HasMaxLength(100).IsRequired();
    }
}
