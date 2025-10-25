using FinanceGate.Core.Enums;

namespace FinanceGate.Application.Interfaces.Authentication;

/// <summary>
/// Service for handling authorization and permissions
/// </summary>
public interface IAuthorizationService
{
    /// <summary>
    /// Checks if user has required role in company
    /// </summary>
    Task<bool> HasRoleAsync(
        Guid userId,
        Guid companyId,
        UserRole role,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Checks if user has any of the required roles
    /// </summary>
    Task<bool> HasAnyRoleAsync(
        Guid userId,
        Guid companyId,
        UserRole[] roles,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Checks if user has specific permission
    /// </summary>
    Task<bool> HasPermissionAsync(
        Guid userId,
        Guid companyId,
        string permission,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Gets user's role in company
    /// </summary>
    Task<UserRole?> GetUserRoleAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Gets all user's permissions in company
    /// </summary>
    Task<IEnumerable<string>> GetUserPermissionsAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Checks if user can access department
    /// </summary>
    Task<bool> CanAccessDepartmentAsync(
        Guid userId,
        Guid companyId,
        Guid departmentId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Checks if user can approve expense
    /// </summary>
    Task<bool> CanApproveExpenseAsync(
        Guid userId,
        Guid expenseId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Checks if user can manage budget
    /// </summary>
    Task<bool> CanManageBudgetAsync(
        Guid userId,
        Guid budgetId,
        CancellationToken cancellationToken = default
    );
}
