using ExamSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Infrastructure.Persistence.Configurations;

public class AnswerOptionConfiguration : IEntityTypeConfiguration<AnswerOption>
{
    public void Configure(EntityTypeBuilder<AnswerOption> builder)
    {
        builder.ToTable("AnswerOptions");
        builder.HasKey(a => a.AnswerOptionId);
        builder.Property(a => a.OptionText).IsRequired().HasMaxLength(1000);
        builder.Property(a => a.IsCorrect).HasDefaultValue(false);
        builder.HasOne(a => a.Question).WithMany(q => q.AnswerOptions).HasForeignKey(a => a.QuestionId);
    }
}