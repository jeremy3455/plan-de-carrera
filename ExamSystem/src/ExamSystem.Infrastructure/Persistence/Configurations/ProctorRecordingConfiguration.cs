using ExamSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Infrastructure.Persistence.Configurations;

public class ProctorRecordingConfiguration : IEntityTypeConfiguration<ProctorRecording>
{
    public void Configure(EntityTypeBuilder<ProctorRecording> builder)
    {
        builder.ToTable("ProctorRecordings");
        builder.HasKey(p => p.RecordingId);
        builder.Property(p => p.StorageUrl).IsRequired().HasMaxLength(1000);
        builder.Property(p => p.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.HasOne(p => p.Session).WithOne(s => s.Recording).HasForeignKey<ProctorRecording>(p => p.SessionId);
    }
}