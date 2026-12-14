---
name: ef-database-conventions
description: Use whenever creating or changing database tables, entities, relationships or migrations in this project.
---

# Folders structure in project

- Everything connected with database should be in /db/ folder.

## /db folder's subfolders:
- Entities
- Repositories
- Repositories/Interfaces
- Specifications
- Configuration

## /db folder's files:
- Database.cs - DbContext file with database structure

# Database conventions

## Tooling
- Manage the schema only with Entity Framework Core (code-first + migrations). No hand-written DDL.
- Configure every entity with Fluent API in its own `IEntityTypeConfiguration<T>` class
  (e.g. `db/Configuration/UserConfiguration.cs`). No data annotations on entities.
- Apply migrations to the test DB first; prod only after explicit approval.

## Table prefix
- Every table has a unique 3-letter uppercase prefix, e.g. Users = `USR`, Notes = `NOT`.
- Every column of a table starts with that prefix and an underscore: `USR_Id`, `USR_Loginname`.
- Primary key is always `<PREFIX>_Id`.
- Keep a list of prefixes in `docs/database.md`; check it before picking a new one so none repeat.

---
name: ef-database-conventions
description: Use whenever creating or changing database tables, entities, relationships or migrations in this project.
---

# Database conventions

## Tooling
- Manage the schema only with Entity Framework Core (code-first + migrations). No hand-written DDL.
- Configure every entity with Fluent API in its own `IEntityTypeConfiguration<T>` class
  (e.g. `Data/Configurations/UserConfiguration.cs`). No data annotations on entities.
- Apply migrations to the test DB first; prod only after explicit approval.

## Table prefix
- Every table has a unique 3-letter uppercase prefix, e.g. Users = `USR`, Notes = `NOT`.
- Every column of a table starts with that prefix and an underscore: `USR_Id`, `USR_Loginname`.
- Primary key is always `<PREFIX>_Id`.
- Keep a list of prefixes in `docs/database.md`; check it before picking a new one so none repeat.

## Foreign keys
- FK column format: `<OWNER_PREFIX>_<TARGET_PREFIX>_Id`.
  Example: Notes (PK `NOT_Id`) referencing Users → `NOT_USR_Id`.
- Two FKs to the same table: add a role suffix, e.g. `NOT_USR_Id_Author`, `NOT_USR_Id_Editor`.

## Entity Class conventions
- Every Entity class should be inherited from BaseEntity class that has Id property
- Every Entity class name should have suffix "Entity", for example Users table's entity class should be UserEntity

# Example
```csharp
public class UserConfiguration : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> b)
    {
        b.ToTable("Users");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("USR_Id");
        b.Property(x => x.Loginname).HasColumnName("USR_Loginname").HasMaxLength(100).IsRequired();
    }
}

public class NoteConfiguration : IEntityTypeConfiguration<NoteEntity>
{
    public void Configure(EntityTypeBuilder<NoteEntity> b)
    {
        b.ToTable("Notes");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("NOT_Id");
        b.Property(x => x.UserId).HasColumnName("NOT_USR_Id");
        b.HasOne(x => x.User).WithMany(u => u.Notes).HasForeignKey(x => x.UserId);
    }
}
```