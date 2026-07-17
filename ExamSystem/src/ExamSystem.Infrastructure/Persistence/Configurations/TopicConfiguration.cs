using ExamSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Infrastructure.Persistence.Configurations;

public class TopicConfiguration : IEntityTypeConfiguration<Topic>
{
    public void Configure(EntityTypeBuilder<Topic> builder)
    {
        builder.ToTable("Topics");
        builder.HasKey(t => t.TopicId);
        builder.Property(t => t.NameMateria).HasColumnName("Name_Materia").IsRequired().HasMaxLength(100);
        builder.HasIndex(t => t.NameMateria).IsUnique();
        builder.Property(t => t.Description).HasMaxLength(500);
        builder.Property(t => t.IsActive).HasDefaultValue(true);
        builder.Property(t => t.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
    }
}