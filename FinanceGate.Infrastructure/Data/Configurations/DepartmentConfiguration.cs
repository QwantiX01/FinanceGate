using FinanceGate.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinanceGate.Infrastructure.Data.Configurations;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("Departments");

        builder.HasKey(d => d.Id);

        // Basic Information
        builder.Property(d => d.Name).IsRequired().HasMaxLength(200);

        builder.HasIndex(d => new { d.CompanyId, d.Name }).IsUnique().HasFilter("[IsDeleted] = 0");

        builder.Property(d => d.Description).HasMaxLength(1000);

        builder.Property(d => d.Code).HasMaxLength(50);

        builder
            .HasIndex(d => new { d.CompanyId, d.Code })
            .IsUnique()
            .HasFilter("[Code] IS NOT NULL AND [IsDeleted] = 0");

        // Budget
        builder.Property(d => d.DefaultBudget).HasColumnType("decimal(18,2)");

        // Status
        builder.Property(d => d.IsActive).HasDefaultValue(true);

        builder.Property(d => d.IsDeleted).HasDefaultValue(false);

        // Timestamps
        builder.Property(d => d.CreatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");

        // Relationships
        builder
            .HasOne(d => d.Company)
            .WithMany(c => c.Departments)
            .HasForeignKey(d => d.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(d => d.ParentDepartment)
            .WithMany(d => d.ChildDepartments)
            .HasForeignKey(d => d.ParentDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(d => d.ManagerUser)
            .WithMany()
            .HasForeignKey(d => d.ManagerUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder
            .HasMany(d => d.UserCompanies)
            .WithOne(uc => uc.Department)
            .HasForeignKey(uc => uc.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder
            .HasMany(d => d.Budgets)
            .WithOne(b => b.Department)
            .HasForeignKey(b => b.DepartmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(d => d.Expenses)
            .WithOne(e => e.Department)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes for queries
        builder.HasIndex(d => new { d.CompanyId, d.IsActive });
        builder.HasIndex(d => d.ParentDepartmentId);
        builder.HasIndex(d => d.ManagerUserId);
    }
}
