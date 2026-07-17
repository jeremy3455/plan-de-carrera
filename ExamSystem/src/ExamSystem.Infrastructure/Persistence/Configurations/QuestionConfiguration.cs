using ExamSystem.Domain.Entities;
using ExamSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Infrastructure.Persistence.Configurations;

public class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("Questions");
        builder.HasKey(q => q.QuestionId);
        builder.Property(q => q.QuestionText).IsRequired().HasMaxLength(2000);
        builder.Property(q => q.QuestionType)
               .HasConversion(qt => qt.ToString(), s => Enum.Parse<QuestionType>(s))
               .HasMaxLength(50);
        builder.Property(q => q.Points).HasColumnType("DECIMAL(5,2)").HasDefaultValue(1.00);
        builder.Property(q => q.IsActive).HasDefaultValue(true);
        builder.Property(q => q.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.HasOne(q => q.Exam).WithMany(e => e.Questions).HasForeignKey(q => q.ExamId);
    }
}