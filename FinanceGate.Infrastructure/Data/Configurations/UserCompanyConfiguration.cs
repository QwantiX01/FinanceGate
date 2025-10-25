using FinanceGate.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinanceGate.Infrastructure.Data.Configurations;

public class UserCompanyConfiguration : IEntityTypeConfiguration<UserCompany>
{
    public void Configure(EntityTypeBuilder<UserCompany> builder)
    {
        builder.ToTable("UserCompanies");

        builder.HasKey(uc => uc.Id);

        // Composite unique index (User can have only one role per company)
        builder.HasIndex(uc => new { uc.UserId, uc.CompanyId }).IsUnique();

        // Foreign Keys
        builder.Property(uc => uc.UserId).IsRequired();

        builder.Property(uc => uc.CompanyId).IsRequired();

        // Role
        builder.Property(uc => uc.Role).IsRequired().HasConversion<string>().HasMaxLength(50);

        builder.HasIndex(uc => uc.Role);

        // Status
        builder.Property(uc => uc.IsActive).HasDefaultValue(true);

        // Invitation
        builder.Property(uc => uc.InvitationToken).HasMaxLength(500);

        builder
            .HasIndex(uc => uc.InvitationToken)
            .IsUnique()
            .HasFilter("[InvitationToken] IS NOT NULL");

        // Timestamps
        builder.Property(uc => uc.JoinedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");

        builder.Property(uc => uc.CreatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");

        // Relationships
        builder
            .HasOne(uc => uc.User)
            .WithMany(u => u.UserCompanies)
            .HasForeignKey(uc => uc.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(uc => uc.Company)
            .WithMany(c => c.UserCompanies)
            .HasForeignKey(uc => uc.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(uc => uc.Department)
            .WithMany(d => d.UserCompanies)
            .HasForeignKey(uc => uc.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes for queries
        builder.HasIndex(uc => new { uc.CompanyId, uc.IsActive });
        builder.HasIndex(uc => new
        {
            uc.CompanyId,
            uc.Role,
            uc.IsActive,
        });
        builder.HasIndex(uc => new { uc.DepartmentId, uc.IsActive });
    }
}
