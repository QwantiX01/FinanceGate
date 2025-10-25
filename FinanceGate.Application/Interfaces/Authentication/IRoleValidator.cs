using FinanceGate.Core.Enums;

namespace FinanceGate.Application.Interfaces.Authentication;

/// <summary>
/// Service for role validation and hierarchy
/// </summary>
public interface IRoleValidator
{
    /// <summary>
    /// Validates if role assignment is valid
    /// </summary>
    bool CanAssignRole(UserRole assignerRole, UserRole roleToAssign);

    /// <summary>
    /// Checks if role can manage another role
    /// </summary>
    bool CanManageRole(UserRole managerRole, UserRole managedRole);

    /// <summary>
    /// Gets role hierarchy level
    /// </summary>
    int GetRoleLevel(UserRole role);

    /// <summary>
    /// Checks if role is higher in hierarchy
    /// </summary>
    bool IsHigherRole(UserRole role1, UserRole role2);

    /// <summary>
    /// Gets all roles that can be assigned by given role
    /// </summary>
    IEnumerable<UserRole> GetAssignableRoles(UserRole assignerRole);

    /// <summary>
    /// Validates role transition
    /// </summary>
    bool CanTransitionRole(UserRole fromRole, UserRole toRole, UserRole assignerRole);

    /// <summary>
    /// Gets role display name
    /// </summary>
    string GetRoleDisplayName(UserRole role);

    /// <summary>
    /// Gets role description
    /// </summary>
    string GetRoleDescription(UserRole role);
}
