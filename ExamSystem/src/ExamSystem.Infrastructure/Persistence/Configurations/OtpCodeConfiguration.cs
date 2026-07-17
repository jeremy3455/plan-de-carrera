using ExamSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Infrastructure.Persistence.Configurations;

public class OtpCodeConfiguration : IEntityTypeConfiguration<OtpCode>
{
    public void Configure(EntityTypeBuilder<OtpCode> builder)
    {
        builder.ToTable("OtpCodes");
        builder.HasKey(o => o.OtpId);
        builder.Property(o => o.Code).IsRequired().HasMaxLength(10);
        builder.Property(o => o.IsUsed).HasDefaultValue(false);
        builder.Property(o => o.CreatedAt).HasColumnName("CreateAt").HasDefaultValueSql("GETUTCDATE()");
        builder.HasOne(o => o.User).WithMany(u => u.OtpCodes).HasForeignKey(o => o.UserId);
    }
}