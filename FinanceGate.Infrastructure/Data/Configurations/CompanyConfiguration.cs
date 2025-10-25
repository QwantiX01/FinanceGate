using FinanceGate.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinanceGate.Infrastructure.Data.Configurations;

public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("Companies");

        builder.HasKey(c => c.Id);

        // Company Information
        builder.Property(c => c.Name).IsRequired().HasMaxLength(200);

        builder.HasIndex(c => c.Name);

        builder.Property(c => c.LegalName).HasMaxLength(300);

        builder.Property(c => c.TaxId).HasMaxLength(50);

        builder
            .HasIndex(c => c.TaxId)
            .IsUnique()
            .HasFilter("[TaxId] IS NOT NULL AND [IsDeleted] = 0");

        builder.Property(c => c.RegistrationNumber).HasMaxLength(50);

        builder.Property(c => c.Website).HasMaxLength(500);

        builder.Property(c => c.Logo).HasMaxLength(500);

        // Contact Information
        builder.Property(c => c.Email).HasMaxLength(256);

        builder.Property(c => c.PhoneNumber).HasMaxLength(20);

        builder.Property(c => c.Address).HasMaxLength(500);

        builder.Property(c => c.City).HasMaxLength(100);

        builder.Property(c => c.State).HasMaxLength(100);

        builder.Property(c => c.PostalCode).HasMaxLength(20);

        builder.Property(c => c.Country).HasMaxLength(100);

        // Settings
        builder.Property(c => c.TimeZone).HasMaxLength(50).HasDefaultValue("UTC");

        builder.Property(c => c.Locale).HasMaxLength(10).HasDefaultValue("en-US");

        builder.Property(c => c.FiscalYearStart).HasMaxLength(5).HasDefaultValue("01-01");

        builder.Property(c => c.DefaultBudget).HasColumnType("decimal(18,2)");

        // Status
        builder.Property(c => c.IsActive).HasDefaultValue(true);

        builder.Property(c => c.IsVerified).HasDefaultValue(false);

        builder.Property(c => c.IsDeleted).HasDefaultValue(false);

        // Subscription
        builder.Property(c => c.SubscriptionTier).HasMaxLength(50);

        // Timestamps
        builder.Property(c => c.CreatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(c => c.CreatedAt);

        // Metadata as JSON
        builder
            .Property(c => c.Metadata)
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

        // Relationships
        builder
            .HasOne(c => c.DefaultCurrency)
            .WithMany()
            .HasForeignKey(c => c.DefaultCurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(c => c.UserCompanies)
            .WithOne(uc => uc.Company)
            .HasForeignKey(uc => uc.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(c => c.Departments)
            .WithOne(d => d.Company)
            .HasForeignKey(d => d.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(c => c.Budgets)
            .WithOne(b => b.Company)
            .HasForeignKey(b => b.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(c => c.Expenses)
            .WithOne(e => e.Company)
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(c => c.Categories)
            .WithOne(cat => cat.Company)
            .HasForeignKey(cat => cat.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
