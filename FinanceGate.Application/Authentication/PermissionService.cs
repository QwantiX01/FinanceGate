using FinanceGate.Application.Interfaces.Authentication;
using FinanceGate.Core.Enums;

namespace FinanceGate.Infrastructure.Services.Authentication;

public class PermissionService : IPermissionService
{
    // Permission constants
    public static class Permissions
    {
        // Company Management
        public const string ViewCompany = "company.view";
        public const string CreateCompany = "company.create";
        public const string EditCompany = "company.edit";
        public const string DeleteCompany = "company.delete";
        public const string ManageCompanySettings = "company.settings";

        // User Management
        public const string ViewUsers = "users.view";
        public const string InviteUsers = "users.invite";
        public const string EditUsers = "users.edit";
        public const string DeleteUsers = "users.delete";
        public const string ManageRoles = "users.roles";

        // Expense Management
        public const string ViewOwnExpenses = "expenses.view.own";
        public const string ViewDepartmentExpenses = "expenses.view.department";
        public const string ViewAllExpenses = "expenses.view.all";
        public const string CreateExpense = "expenses.create";
        public const string EditOwnExpense = "expenses.edit.own";
        public const string EditDepartmentExpense = "expenses.edit.department";
        public const string EditAllExpenses = "expenses.edit.all";
        public const string DeleteOwnExpense = "expenses.delete.own";
        public const string DeleteDepartmentExpense = "expenses.delete.department";
        public const string DeleteAllExpenses = "expenses.delete.all";

        // Approval Workflow
        public const string ApproveDepartmentExpenses = "approval.department";
        public const string ApproveCompanyExpenses = "approval.company";
        public const string ApproveAllExpenses = "approval.all";
        public const string ViewApprovalQueue = "approval.queue.view";

        // Budget Management
        public const string ViewDepartmentBudget = "budget.view.department";
        public const string ViewAllBudgets = "budget.view.all";
        public const string CreateBudget = "budget.create";
        public const string EditDepartmentBudget = "budget.edit.department";
        public const string EditAllBudgets = "budget.edit.all";
        public const string DeleteBudget = "budget.delete";
        public const string AllocateBudget = "budget.allocate";

        // Reports & Analytics
        public const string ViewOwnReports = "reports.view.own";
        public const string ViewDepartmentReports = "reports.view.department";
        public const string ViewAllReports = "reports.view.all";
        public const string GenerateReports = "reports.generate";
        public const string ExportReports = "reports.export";
        public const string ViewAnalytics = "analytics.view";
        public const string ViewAdvancedAnalytics = "analytics.advanced";

        // Department Management
        public const string ViewDepartments = "departments.view";
        public const string CreateDepartment = "departments.create";
        public const string EditDepartment = "departments.edit";
        public const string DeleteDepartment = "departments.delete";

        // Category Management
        public const string ViewCategories = "categories.view";
        public const string ManageCategories = "categories.manage";

        // Document Management
        public const string UploadDocuments = "documents.upload";
        public const string ViewOwnDocuments = "documents.view.own";
        public const string ViewAllDocuments = "documents.view.all";
        public const string DeleteDocuments = "documents.delete";

        // System Administration
        public const string ManageSystemSettings = "system.settings";
        public const string ViewAuditLogs = "system.audit";
        public const string ManageAllCompanies = "system.companies";
        public const string ViewGlobalAnalytics = "system.analytics";
    }

    private static readonly Dictionary<UserRole, HashSet<string>> RolePermissions = new()
    {
        {
            UserRole.Employee,
            new HashSet<string>
            {
                Permissions.ViewCompany,
                Permissions.ViewOwnExpenses,
                Permissions.CreateExpense,
                Permissions.EditOwnExpense,
                Permissions.DeleteOwnExpense,
                Permissions.ViewOwnReports,
                Permissions.UploadDocuments,
                Permissions.ViewOwnDocuments,
                Permissions.ViewCategories,
                Permissions.ViewDepartmentBudget,
            }
        },
        {
            UserRole.DepartmentManager,
            new HashSet<string>
            {
                // Inherit Employee permissions
                Permissions.ViewCompany,
                Permissions.ViewOwnExpenses,
                Permissions.CreateExpense,
                Permissions.EditOwnExpense,
                Permissions.DeleteOwnExpense,
                Permissions.ViewOwnReports,
                Permissions.UploadDocuments,
                Permissions.ViewOwnDocuments,
                Permissions.ViewCategories,
                // Manager specific
                Permissions.ViewDepartmentExpenses,
                Permissions.EditDepartmentExpense,
                Permissions.DeleteDepartmentExpense,
                Permissions.ApproveDepartmentExpenses,
                Permissions.ViewApprovalQueue,
                Permissions.ViewDepartmentBudget,
                Permissions.EditDepartmentBudget,
                Permissions.ViewDepartmentReports,
                Permissions.ViewAllDocuments,
                Permissions.ViewDepartments,
            }
        },
        {
            UserRole.FinancialDirector,
            new HashSet<string>
            {
                // Inherit Manager permissions
                Permissions.ViewCompany,
                Permissions.ViewOwnExpenses,
                Permissions.ViewDepartmentExpenses,
                Permissions.ViewAllExpenses,
                Permissions.CreateExpense,
                Permissions.EditOwnExpense,
                Permissions.EditDepartmentExpense,
                Permissions.EditAllExpenses,
                Permissions.DeleteOwnExpense,
                Permissions.DeleteDepartmentExpense,
                Permissions.DeleteAllExpenses,
                // Financial Director specific
                Permissions.ApproveDepartmentExpenses,
                Permissions.ApproveCompanyExpenses,
                Permissions.ViewApprovalQueue,
                Permissions.ViewAllBudgets,
                Permissions.CreateBudget,
                Permissions.EditAllBudgets,
                Permissions.DeleteBudget,
                Permissions.AllocateBudget,
                Permissions.ViewAllReports,
                Permissions.GenerateReports,
                Permissions.ExportReports,
                Permissions.ViewAnalytics,
                Permissions.ViewAdvancedAnalytics,
                Permissions.ViewAllDocuments,
                Permissions.DeleteDocuments,
                Permissions.ViewDepartments,
                Permissions.ManageCategories,
                Permissions.ViewAuditLogs,
            }
        },
        {
            UserRole.Owner,
            new HashSet<string>
            {
                // All Financial Director permissions plus
                Permissions.ViewCompany,
                Permissions.EditCompany,
                Permissions.ManageCompanySettings,
                Permissions.ViewUsers,
                Permissions.InviteUsers,
                Permissions.EditUsers,
                Permissions.DeleteUsers,
                Permissions.ManageRoles,
                Permissions.ViewAllExpenses,
                Permissions.EditAllExpenses,
                Permissions.DeleteAllExpenses,
                Permissions.ApproveAllExpenses,
                Permissions.ViewApprovalQueue,
                Permissions.ViewAllBudgets,
                Permissions.CreateBudget,
                Permissions.EditAllBudgets,
                Permissions.DeleteBudget,
                Permissions.AllocateBudget,
                Permissions.ViewAllReports,
                Permissions.GenerateReports,
                Permissions.ExportReports,
                Permissions.ViewAnalytics,
                Permissions.ViewAdvancedAnalytics,
                Permissions.ViewAllDocuments,
                Permissions.DeleteDocuments,
                Permissions.ViewDepartments,
                Permissions.CreateDepartment,
                Permissions.EditDepartment,
                Permissions.DeleteDepartment,
                Permissions.ManageCategories,
                Permissions.ViewAuditLogs,
            }
        },
        {
            UserRole.SuperAdmin,
            new HashSet<string>
            {
                // All permissions including system-wide
                Permissions.ViewCompany,
                Permissions.CreateCompany,
                Permissions.EditCompany,
                Permissions.DeleteCompany,
                Permissions.ManageCompanySettings,
                Permissions.ViewUsers,
                Permissions.InviteUsers,
                Permissions.EditUsers,
                Permissions.DeleteUsers,
                Permissions.ManageRoles,
                Permissions.ViewAllExpenses,
                Permissions.EditAllExpenses,
                Permissions.DeleteAllExpenses,
                Permissions.ApproveAllExpenses,
                Permissions.ViewAllBudgets,
                Permissions.CreateBudget,
                Permissions.EditAllBudgets,
                Permissions.DeleteBudget,
                Permissions.AllocateBudget,
                Permissions.ViewAllReports,
                Permissions.GenerateReports,
                Permissions.ExportReports,
                Permissions.ViewAnalytics,
                Permissions.ViewAdvancedAnalytics,
                Permissions.ViewAllDocuments,
                Permissions.DeleteDocuments,
                Permissions.ViewDepartments,
                Permissions.CreateDepartment,
                Permissions.EditDepartment,
                Permissions.DeleteDepartment,
                Permissions.ManageCategories,
                Permissions.ManageSystemSettings,
                Permissions.ViewAuditLogs,
                Permissions.ManageAllCompanies,
                Permissions.ViewGlobalAnalytics,
            }
        },
    };

    public IEnumerable<string> GetPermissionsForRole(UserRole role)
    {
        return RolePermissions.TryGetValue(role, out var permissions)
            ? permissions
            : Enumerable.Empty<string>();
    }

    public bool RoleHasPermission(UserRole role, string permission)
    {
        return RolePermissions.TryGetValue(role, out var permissions)
            && permissions.Contains(permission);
    }

    public IEnumerable<string> GetAllPermissions()
    {
        return typeof(Permissions)
            .GetFields()
            .Where(f => f.IsLiteral && !f.IsInitOnly)
            .Select(f => f.GetValue(null)?.ToString())
            .Where(p => p != null)!;
    }

    public Dictionary<string, List<string>> GetPermissionsByCategory()
    {
        var permissions = GetAllPermissions().ToList();
        var categories = new Dictionary<string, List<string>>();

        foreach (var permission in permissions)
        {
            var category = permission.Split('.')[0];
            if (!categories.ContainsKey(category))
            {
                categories[category] = new List<string>();
            }
            categories[category].Add(permission);
        }

        return categories;
    }

    public bool IsValidPermission(string permission)
    {
        return GetAllPermissions().Contains(permission);
    }
}
