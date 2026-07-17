using ExamSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Infrastructure.Persistence.Configurations;

public class ExamConfiguration : IEntityTypeConfiguration<Exam>
{
    public void Configure(EntityTypeBuilder<Exam> builder)
    {
        builder.ToTable("Exams");
        builder.HasKey(e => e.ExamId);
        builder.Property(e => e.Title).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Description).HasMaxLength(1000);
        builder.Property(e => e.TimeLimitMin).HasDefaultValue(60);
        builder.Property(e => e.PassingScore).HasColumnType("DECIMAL(5,2)").HasDefaultValue(60.00);
        builder.Property(e => e.IsActive).HasDefaultValue(true);
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.HasOne(e => e.Topic).WithMany(t => t.Exams).HasForeignKey(e => e.TopicId);
        builder.HasOne(e => e.CreatedBy).WithMany().HasForeignKey(e => e.CreatedByUser);
    }
}