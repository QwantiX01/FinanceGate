using System.Reflection;
using FinanceGate.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinanceGate.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    // Users & Authentication
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<UserCompany> UserCompanies { get; set; } = null!;

    // Company & Organization
    public DbSet<Company> Companies { get; set; } = null!;
    public DbSet<Department> Departments { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;

    // Expenses
    public DbSet<Expense> Expenses { get; set; } = null!;
    public DbSet<SingleExpense> SingleExpenses { get; set; } = null!;
    public DbSet<RecurringExpense> RecurringExpenses { get; set; } = null!;
    public DbSet<PlannedExpense> PlannedExpenses { get; set; } = null!;
    public DbSet<CapitalExpense> CapitalExpenses { get; set; } = null!;

    // Budget
    public DbSet<Budget> Budgets { get; set; } = null!;
    public DbSet<BudgetAllocation> BudgetAllocations { get; set; } = null!;

    // Approval
    public DbSet<ApprovalWorkflow> ApprovalWorkflows { get; set; } = null!;
    public DbSet<ApprovalHistory> ApprovalHistories { get; set; } = null!;

    // Documents
    public DbSet<Document> Documents { get; set; } = null!;

    // Currency
    public DbSet<Currency> Currencies { get; set; } = null!;
    public DbSet<ExchangeRate> ExchangeRates { get; set; } = null!;

    // Notifications & Audit
    public DbSet<Notification> Notifications { get; set; } = null!;
    public DbSet<AuditLog> AuditLogs { get; set; } = null!;

    // Reports
    public DbSet<Report> Reports { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations from assembly
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Global query filters for soft delete
        modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
        modelBuilder.Entity<Company>().HasQueryFilter(c => !c.IsDeleted);
        modelBuilder.Entity<Department>().HasQueryFilter(d => !d.IsDeleted);
        modelBuilder.Entity<Expense>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Budget>().HasQueryFilter(b => !b.IsDeleted);

        // Seed initial data
        SeedInitialData(modelBuilder);
    }

    private void SeedInitialData(ModelBuilder modelBuilder)
    {
        // Seed currencies
        modelBuilder
            .Entity<Currency>()
            .HasData(
                new Currency
                {
                    Id = Guid.NewGuid(),
                    Code = "USD",
                    Name = "US Dollar",
                    Symbol = "$",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                },
                new Currency
                {
                    Id = Guid.NewGuid(),
                    Code = "EUR",
                    Name = "Euro",
                    Symbol = "€",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                },
                new Currency
                {
                    Id = Guid.NewGuid(),
                    Code = "UAH",
                    Name = "Ukrainian Hryvnia",
                    Symbol = "₴",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                },
                new Currency
                {
                    Id = Guid.NewGuid(),
                    Code = "GBP",
                    Name = "British Pound",
                    Symbol = "£",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                },
                new Currency
                {
                    Id = Guid.NewGuid(),
                    Code = "PLN",
                    Name = "Polish Zloty",
                    Symbol = "zł",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                }
            );
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Update timestamps automatically
        var entries = ChangeTracker
            .Entries()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity is IEntity entity)
                {
                    entity.CreatedAt = DateTime.UtcNow;
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                if (entry.Entity is IEntity entity)
                {
                    entity.UpdatedAt = DateTime.UtcNow;
                }
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}

// Interface for automatic timestamp management
public interface IEntity
{
    DateTime CreatedAt { get; set; }
    DateTime? UpdatedAt { get; set; }
}
