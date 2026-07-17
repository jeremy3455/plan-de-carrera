using ExamSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Infrastructure.Persistence.Configurations;

public class ExamResultConfiguration : IEntityTypeConfiguration<ExamResult>
{
    public void Configure(EntityTypeBuilder<ExamResult> builder)
    {
        builder.ToTable("ExamResults");
        builder.HasKey(r => r.ResultId);
        builder.HasIndex(r => r.SessionId).IsUnique();
        builder.Property(r => r.TotalScore).HasColumnType("DECIMAL(5,2)");
        builder.Property(r => r.MaxScore).HasColumnType("DECIMAL(5,2)");
        builder.Property(r => r.Percentage).HasColumnType("DECIMAL(5,2)");
        builder.Property(r => r.CompletedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.HasOne(r => r.Session).WithOne(s => s.Result).HasForeignKey<ExamResult>(r => r.SessionId);
        builder.HasOne(r => r.User).WithMany().HasForeignKey(r => r.UserId);
        builder.HasOne(r => r.Exam).WithMany().HasForeignKey(r => r.ExamId);
    }
}