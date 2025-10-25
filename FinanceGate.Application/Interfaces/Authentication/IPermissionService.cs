using FinanceGate.Core.Enums;

namespace FinanceGate.Application.Interfaces.Authentication;

/// <summary>
/// Service for managing permissions
/// </summary>
public interface IPermissionService
{
    /// <summary>
    /// Gets all permissions for a role
    /// </summary>
    IEnumerable<string> GetPermissionsForRole(UserRole role);

    /// <summary>
    /// Checks if role has specific permission
    /// </summary>
    bool RoleHasPermission(UserRole role, string permission);

    /// <summary>
    /// Gets all available permissions
    /// </summary>
    IEnumerable<string> GetAllPermissions();

    /// <summary>
    /// Gets permission categories
    /// </summary>
    Dictionary<string, List<string>> GetPermissionsByCategory();

    /// <summary>
    /// Validates permission name
    /// </summary>
    bool IsValidPermission(string permission);
}
