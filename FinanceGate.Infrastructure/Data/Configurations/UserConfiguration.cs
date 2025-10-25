using FinanceGate.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinanceGate.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(u => u.Id);

        // Email
        builder.Property(u => u.Email).IsRequired().HasMaxLength(256);

        builder.HasIndex(u => u.Email).IsUnique().HasFilter("[IsDeleted] = 0");

        // Password
        builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(500);

        // Personal Info
        builder.Property(u => u.FirstName).IsRequired().HasMaxLength(100);

        builder.Property(u => u.LastName).IsRequired().HasMaxLength(100);

        builder.Property(u => u.PhoneNumber).HasMaxLength(20);

        builder.Property(u => u.Avatar).HasMaxLength(500);

        // Settings
        builder.Property(u => u.Locale).HasMaxLength(10).HasDefaultValue("en-US");

        builder.Property(u => u.TimeZone).HasMaxLength(50).HasDefaultValue("UTC");

        // Status
        builder.Property(u => u.IsActive).HasDefaultValue(true);

        builder.Property(u => u.IsEmailConfirmed).HasDefaultValue(false);

        builder.Property(u => u.IsPhoneConfirmed).HasDefaultValue(false);

        builder.Property(u => u.IsTwoFactorEnabled).HasDefaultValue(false);

        builder.Property(u => u.IsDeleted).HasDefaultValue(false);

        // Tokens
        builder.Property(u => u.EmailConfirmationToken).HasMaxLength(500);

        builder.Property(u => u.PasswordResetToken).HasMaxLength(500);

        builder.Property(u => u.RefreshToken).HasMaxLength(500);

        builder.Property(u => u.TwoFactorSecret).HasMaxLength(500);

        // Timestamps
        builder.Property(u => u.CreatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(u => u.CreatedAt);
        builder.HasIndex(u => u.LastLoginAt);

        // Metadata as JSON
        builder
            .Property(u => u.Metadata)
            .HasColumnType("nvarchar(max)")
            .HasConversion(
                v =>
                    System.Text.Json.JsonSerializer.Serialize(
                        v,
                        (System.Text.Json.JsonSerializerOptions?)null
                    ),
                v =>
                    System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(
                        v,
                        (System.Text.Json.JsonSerializerOptions?)null
                    )
            );

        // Two-Factor Recovery Codes as JSON
        builder
            .Property(u => u.TwoFactorRecoveryCodes)
            .HasColumnType("nvarchar(max)")
            .HasConversion(
                v =>
                    System.Text.Json.JsonSerializer.Serialize(
                        v,
                        (System.Text.Json.JsonSerializerOptions?)null
                    ),
                v =>
                    System.Text.Json.JsonSerializer.Deserialize<string[]>(
                        v,
                        (System.Text.Json.JsonSerializerOptions?)null
                    )
            );

        // Relationships
        builder
            .HasMany(u => u.UserCompanies)
            .WithOne(uc => uc.User)
            .HasForeignKey(uc => uc.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(u => u.Expenses)
            .WithOne(e => e.CreatedByUser)
            .HasForeignKey(e => e.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(u => u.ApprovalHistories)
            .WithOne(ah => ah.ApprovedByUser)
            .HasForeignKey(ah => ah.ApprovedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(u => u.AuditLogs)
            .WithOne(al => al.User)
            .HasForeignKey(al => al.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(u => u.Notifications)
            .WithOne(n => n.User)
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(u => u.Documents)
            .WithOne(d => d.UploadedByUser)
            .HasForeignKey(d => d.UploadedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
