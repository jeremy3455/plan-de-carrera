using ExamSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Infrastructure.Persistence.Configurations;

public class ExamSessionAnswerConfiguration : IEntityTypeConfiguration<ExamSessionAnswer>
{
    public void Configure(EntityTypeBuilder<ExamSessionAnswer> builder)
    {
        builder.ToTable("ExamSessionAnswers");
        builder.HasKey(a => a.AnswerId);
        builder.Property(a => a.OpenTextAnswer).HasColumnType("NVARCHAR(MAX)");
        builder.Property(a => a.AnsweredAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(a => a.Session)
               .WithMany(s => s.Answers)
               .HasForeignKey(a => a.SessionId);

        builder.HasOne(a => a.Question)
               .WithMany()
               .HasForeignKey(a => a.QuestionId);

        builder.HasOne(a => a.AnswerOption)
               .WithMany()
               .HasForeignKey(a => a.SelectedOption);
    }
}