using FinanceGate.Core.Entities;
using FinanceGate.Core.Enums;

namespace FinanceGate.Application.Interfaces.User;

/// <summary>
/// Repository interface for User data access
/// </summary>
public interface IUserRepository
{
    // Basic CRUD
    Task<UserEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UserEntity?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IEnumerable<UserEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<UserEntity> AddAsync(UserEntity user, CancellationToken cancellationToken = default);
    Task<UserEntity> UpdateAsync(UserEntity user, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> SoftDeleteAsync(Guid id, CancellationToken cancellationToken = default);

    // Queries
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<UserEntity?> GetByRefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default
    );
    Task<UserEntity?> GetByEmailConfirmationTokenAsync(
        string token,
        CancellationToken cancellationToken = default
    );
    Task<UserEntity?> GetByPasswordResetTokenAsync(
        string token,
        CancellationToken cancellationToken = default
    );

    // User-Company Relationships
    Task<IEnumerable<UserCompany>> GetUserCompaniesAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    );
    Task<UserCompany?> GetUserCompanyAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<UserEntity>> GetUsersByCompanyAsync(
        Guid companyId,
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<UserEntity>> GetUsersByCompanyAndRoleAsync(
        Guid companyId,
        UserRole role,
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<UserEntity>> GetUsersByDepartmentAsync(
        Guid departmentId,
        CancellationToken cancellationToken = default
    );

    // Role Management
    Task<UserRole?> GetUserRoleInCompanyAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    );
    Task<bool> HasRoleInCompanyAsync(
        Guid userId,
        Guid companyId,
        UserRole role,
        CancellationToken cancellationToken = default
    );
    Task<bool> UpdateUserRoleAsync(
        Guid userId,
        Guid companyId,
        UserRole newRole,
        CancellationToken cancellationToken = default
    );

    // Pagination & Filtering
    Task<(IEnumerable<UserEntity> Users, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? searchTerm = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default
    );

    Task<(IEnumerable<UserEntity> Users, int TotalCount)> GetPagedByCompanyAsync(
        Guid companyId,
        int page,
        int pageSize,
        string? searchTerm = null,
        UserRole? role = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default
    );

    // Statistics
    Task<int> GetTotalUsersCountAsync(CancellationToken cancellationToken = default);
    Task<int> GetActiveUsersCountAsync(CancellationToken cancellationToken = default);
    Task<int> GetUsersByCompanyCountAsync(
        Guid companyId,
        CancellationToken cancellationToken = default
    );
    Task<Dictionary<UserRole, int>> GetUsersCountByRoleAsync(
        Guid companyId,
        CancellationToken cancellationToken = default
    );

    // Bulk Operations
    Task<IEnumerable<UserEntity>> AddRangeAsync(
        IEnumerable<UserEntity> users,
        CancellationToken cancellationToken = default
    );
    Task<bool> UpdateRangeAsync(
        IEnumerable<UserEntity> users,
        CancellationToken cancellationToken = default
    );
    Task<bool> DeleteRangeAsync(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default
    );

    // Activity Tracking
    Task<bool> UpdateLastLoginAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<UserEntity>> GetRecentlyActiveUsersAsync(
        int days,
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<UserEntity>> GetInactiveUsersAsync(
        int days,
        CancellationToken cancellationToken = default
    );
}
