using FinanceGate.Application.Interfaces.Authentication;
using FinanceGate.Core.Enums;

namespace FinanceGate.Infrastructure.Services.Authentication;

public class RoleValidator : IRoleValidator
{
    private static readonly Dictionary<UserRole, int> RoleHierarchy = new()
    {
        { UserRole.Employee, 1 },
        { UserRole.DepartmentManager, 2 },
        { UserRole.FinancialDirector, 3 },
        { UserRole.Owner, 4 },
        { UserRole.SuperAdmin, 5 },
    };

    private static readonly Dictionary<UserRole, string> RoleDisplayNames = new()
    {
        { UserRole.Employee, "Employee" },
        { UserRole.DepartmentManager, "Department Manager" },
        { UserRole.FinancialDirector, "Financial Director" },
        { UserRole.Owner, "Company Owner" },
        { UserRole.SuperAdmin, "Super Administrator" },
    };

    private static readonly Dictionary<UserRole, string> RoleDescriptions = new()
    {
        { UserRole.Employee, "Can create and manage own expenses, view personal statistics" },
        {
            UserRole.DepartmentManager,
            "Can manage department expenses, approve department requests, view department analytics"
        },
        {
            UserRole.FinancialDirector,
            "Can manage all budgets, approve high-value expenses, generate financial reports"
        },
        { UserRole.Owner, "Full company management, user management, all financial operations" },
        {
            UserRole.SuperAdmin,
            "System-wide administration, manage all companies, global analytics"
        },
    };

    public bool CanAssignRole(UserRole assignerRole, UserRole roleToAssign)
    {
        // SuperAdmin can assign any role
        if (assignerRole == UserRole.SuperAdmin)
            return true;

        // Owner can assign roles up to FinancialDirector
        if (assignerRole == UserRole.Owner)
            return roleToAssign <= UserRole.FinancialDirector;

        // FinancialDirector can assign up to DepartmentManager
        if (assignerRole == UserRole.FinancialDirector)
            return roleToAssign <= UserRole.DepartmentManager;

        // DepartmentManager can only assign Employee
        if (assignerRole == UserRole.DepartmentManager)
            return roleToAssign == UserRole.Employee;

        return false;
    }

    public bool CanManageRole(UserRole managerRole, UserRole managedRole)
    {
        return GetRoleLevel(managerRole) > GetRoleLevel(managedRole);
    }

    public int GetRoleLevel(UserRole role)
    {
        return RoleHierarchy.TryGetValue(role, out var level) ? level : 0;
    }

    public bool IsHigherRole(UserRole role1, UserRole role2)
    {
        return GetRoleLevel(role1) > GetRoleLevel(role2);
    }

    public IEnumerable<UserRole> GetAssignableRoles(UserRole assignerRole)
    {
        var assignerLevel = GetRoleLevel(assignerRole);

        return RoleHierarchy
            .Where(kvp => kvp.Value < assignerLevel)
            .Select(kvp => kvp.Key)
            .OrderBy(GetRoleLevel);
    }

    public bool CanTransitionRole(UserRole fromRole, UserRole toRole, UserRole assignerRole)
    {
        // Can't downgrade to a higher role without proper permissions
        if (IsHigherRole(toRole, fromRole))
        {
            return CanAssignRole(assignerRole, toRole);
        }

        // Can always downgrade if you can manage the current role
        return CanManageRole(assignerRole, fromRole);
    }

    public string GetRoleDisplayName(UserRole role)
    {
        return RoleDisplayNames.TryGetValue(role, out var name) ? name : role.ToString();
    }

    public string GetRoleDescription(UserRole role)
    {
        return RoleDescriptions.TryGetValue(role, out var description)
            ? description
            : "No description available";
    }
}
