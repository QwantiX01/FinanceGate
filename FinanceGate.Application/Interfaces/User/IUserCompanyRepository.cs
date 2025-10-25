using FinanceGate.Core.Entities;
using FinanceGate.Core.Enums;

namespace FinanceGate.Application.Interfaces.User;

/// <summary>
/// Repository for managing User-Company relationships
/// </summary>
public interface IUserCompanyRepository
{
    // Basic CRUD
    Task<UserCompany?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UserCompany?> GetByUserAndCompanyAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    );
    Task<UserCompany> AddAsync(
        UserCompany userCompany,
        CancellationToken cancellationToken = default
    );
    Task<UserCompany> UpdateAsync(
        UserCompany userCompany,
        CancellationToken cancellationToken = default
    );
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> RemoveUserFromCompanyAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    );

    // Queries
    Task<bool> ExistsAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<UserCompany>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<UserCompany>> GetByCompanyIdAsync(
        Guid companyId,
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<UserCompany>> GetByDepartmentIdAsync(
        Guid departmentId,
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<UserCompany>> GetByRoleAsync(
        Guid companyId,
        UserRole role,
        CancellationToken cancellationToken = default
    );

    // Invitation
    Task<UserCompany?> GetByInvitationTokenAsync(
        string token,
        CancellationToken cancellationToken = default
    );
    Task<bool> AcceptInvitationAsync(string token, CancellationToken cancellationToken = default);
    Task<bool> RejectInvitationAsync(string token, CancellationToken cancellationToken = default);
    Task<IEnumerable<UserCompany>> GetPendingInvitationsAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<UserCompany>> GetPendingInvitationsByCompanyAsync(
        Guid companyId,
        CancellationToken cancellationToken = default
    );

    // Role Management
    Task<bool> UpdateRoleAsync(
        Guid userId,
        Guid companyId,
        UserRole newRole,
        CancellationToken cancellationToken = default
    );
    Task<UserRole?> GetUserRoleAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    );
    Task<bool> HasRoleAsync(
        Guid userId,
        Guid companyId,
        UserRole role,
        CancellationToken cancellationToken = default
    );

    // Department Assignment
    Task<bool> AssignToDepartmentAsync(
        Guid userId,
        Guid companyId,
        Guid departmentId,
        CancellationToken cancellationToken = default
    );
    Task<bool> RemoveFromDepartmentAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    );
    Task<Guid?> GetUserDepartmentAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    );

    // Status Management
    Task<bool> ActivateAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    );
    Task<bool> DeactivateAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    );
    Task<bool> IsActiveAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    );

    // Statistics
    Task<int> GetActiveUsersCountAsync(
        Guid companyId,
        CancellationToken cancellationToken = default
    );
    Task<int> GetUsersCountByRoleAsync(
        Guid companyId,
        UserRole role,
        CancellationToken cancellationToken = default
    );
    Task<Dictionary<UserRole, int>> GetRoleDistributionAsync(
        Guid companyId,
        CancellationToken cancellationToken = default
    );
    Task<int> GetPendingInvitationsCountAsync(
        Guid companyId,
        CancellationToken cancellationToken = default
    );

    // Bulk Operations
    Task<IEnumerable<UserCompany>> AddRangeAsync(
        IEnumerable<UserCompany> userCompanies,
        CancellationToken cancellationToken = default
    );
    Task<bool> RemoveRangeAsync(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default
    );
}
