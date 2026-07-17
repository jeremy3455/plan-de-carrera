using ExamSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Infrastructure.Persistence.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");
        builder.HasKey(r => r.RolesId);
        builder.Property(r => r.DataName).HasColumnName("Data_Name").IsRequired().HasMaxLength(50);
        builder.HasIndex(r => r.DataName).IsUnique();
        builder.Property(r => r.DataDesp).HasColumnName("Data_Desp").HasMaxLength(200);
        builder.Property(r => r.CreatedAt).HasColumnName("CreateAt").HasDefaultValueSql("GETUTCDATE()");
    }
}