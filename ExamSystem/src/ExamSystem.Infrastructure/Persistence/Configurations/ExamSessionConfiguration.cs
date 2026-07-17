using ExamSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Infrastructure.Persistence.Configurations;

public class ExamSessionConfiguration : IEntityTypeConfiguration<ExamSession>
{
    public void Configure(EntityTypeBuilder<ExamSession> builder)
    {
        builder.ToTable("ExamSessions");
        builder.HasKey(s => s.SessionId);
        builder.Property(s => s.Status).HasMaxLength(20).HasDefaultValue("InProgress");
        builder.Property(s => s.IpAddress).HasMaxLength(50);
        builder.Property(s => s.UserAgent).HasMaxLength(500);
        builder.Property(s => s.StartedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.HasOne(s => s.User).WithMany(u => u.ExamSessions).HasForeignKey(s => s.UserId);
        builder.HasOne(s => s.Exam).WithMany(e => e.Sessions).HasForeignKey(s => s.ExamId);
    }
}