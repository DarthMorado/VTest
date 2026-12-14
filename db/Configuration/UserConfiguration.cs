using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VTest.Db.Entities;

namespace VTest.Db.Configuration;

public class UserConfiguration : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> b)
    {
        b.ToTable("Users");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("USR_Id");
        b.Property(x => x.Username).HasColumnName("USR_Username").HasMaxLength(256).IsRequired();
        b.Property(x => x.Token).HasColumnName("USR_Token").HasMaxLength(2048);
    }
}
