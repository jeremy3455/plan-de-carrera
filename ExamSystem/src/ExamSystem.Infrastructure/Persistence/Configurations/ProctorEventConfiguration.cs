using ExamSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Infrastructure.Persistence.Configurations;

public class ProctorEventConfiguration : IEntityTypeConfiguration<ProctorEvent>
{
    public void Configure(EntityTypeBuilder<ProctorEvent> builder)
    {
        builder.ToTable("ProctorEvents");
        builder.HasKey(p => p.EventId);
        builder.Property(p => p.EventType).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Description).HasMaxLength(500);
        builder.Property(p => p.OccurredAt).HasDefaultValueSql("GETUTCDATE()");
        builder.HasOne(p => p.Session).WithMany(s => s.ProctorEvents).HasForeignKey(p => p.SessionId);
    }
}