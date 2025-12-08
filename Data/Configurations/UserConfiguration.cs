using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyApi.Models;

namespace MyApi.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> entity)
    {
        entity.ToTable("users");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.FirstName).HasColumnName("first_name");
        entity.Property(e => e.LastName).HasColumnName("last_name");
        entity.Property(e => e.Email).HasColumnName("email");

        // 🔥 Индекс email
        entity.HasIndex(e => e.Email)
            .HasDatabaseName("idx_users_email")
            .IsUnique();
    }
}
