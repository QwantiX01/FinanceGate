using FinanceGate.Application.Interfaces.User;
using FinanceGate.Core.Entities;
using FinanceGate.Core.Enums;
using FinanceGate.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FinanceGate.Infrastructure.Data.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UserRepository> _logger;

    public UserRepository(ApplicationDbContext context, ILogger<UserRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    #region Basic CRUD

    public async Task<UserEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            return await _context
                .Users.Include(u => u.UserCompanies)
                .ThenInclude(uc => uc.Company)
                .Include(u => u.UserCompanies)
                .ThenInclude(uc => uc.Department)
                .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user by id: {UserId}", id);
            throw;
        }
    }

    public async Task<UserEntity?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            return await _context
                .Users.Include(u => u.UserCompanies)
                .ThenInclude(uc => uc.Company)
                .Include(u => u.UserCompanies)
                .ThenInclude(uc => uc.Department)
                .FirstOrDefaultAsync(
                    u => u.Email.ToLower() == email.ToLower() && !u.IsDeleted,
                    cancellationToken
                );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user by email: {Email}", email);
            throw;
        }
    }

    public async Task<IEnumerable<UserEntity>> GetAllAsync(
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            return await _context
                .Users.Where(u => !u.IsDeleted)
                .Include(u => u.UserCompanies)
                .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all users");
            throw;
        }
    }

    public async Task<UserEntity> AddAsync(
        UserEntity user,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            user.CreatedAt = DateTime.UtcNow;
            await _context.Users.AddAsync(user, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("User created: {UserId} - {Email}", user.Id, user.Email);
            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding user: {Email}", user.Email);
            throw;
        }
    }

    public async Task<UserEntity> UpdateAsync(
        UserEntity user,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            user.UpdatedAt = DateTime.UtcNow;
            _context.Users.Update(user);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("User updated: {UserId}", user.Id);
            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user: {UserId}", user.Id);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _context.Users.FindAsync(new object[] { id }, cancellationToken);
            if (user == null)
                return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("User deleted: {UserId}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user: {UserId}", id);
            throw;
        }
    }

    public async Task<bool> SoftDeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _context.Users.FindAsync(new object[] { id }, cancellationToken);
            if (user == null)
                return false;

            user.IsDeleted = true;
            user.DeletedAt = DateTime.UtcNow;
            user.IsActive = false;
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("User soft deleted: {UserId}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error soft deleting user: {UserId}", id);
            throw;
        }
    }

    #endregion

    #region Queries

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Users.AnyAsync(u => u.Id == id && !u.IsDeleted, cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(
        string email,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.Users.AnyAsync(
            u => u.Email.ToLower() == email.ToLower() && !u.IsDeleted,
            cancellationToken
        );
    }

    public async Task<UserEntity?> GetByRefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .Users.Include(u => u.UserCompanies)
            .FirstOrDefaultAsync(
                u => u.RefreshToken == refreshToken && !u.IsDeleted,
                cancellationToken
            );
    }

    public async Task<UserEntity?> GetByEmailConfirmationTokenAsync(
        string token,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.Users.FirstOrDefaultAsync(
            u => u.EmailConfirmationToken == token && !u.IsDeleted,
            cancellationToken
        );
    }

    public async Task<UserEntity?> GetByPasswordResetTokenAsync(
        string token,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.Users.FirstOrDefaultAsync(
            u => u.PasswordResetToken == token && !u.IsDeleted,
            cancellationToken
        );
    }

    #endregion

    #region User-Company Relationships

    public async Task<IEnumerable<UserCompany>> GetUserCompaniesAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Include(uc => uc.Company)
            .Include(uc => uc.Department)
            .Where(uc => uc.UserId == userId && uc.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<UserCompany?> GetUserCompanyAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Include(uc => uc.Company)
            .Include(uc => uc.Department)
            .FirstOrDefaultAsync(
                uc => uc.UserId == userId && uc.CompanyId == companyId && uc.IsActive,
                cancellationToken
            );
    }

    public async Task<IEnumerable<UserEntity>> GetUsersByCompanyAsync(
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Where(uc => uc.CompanyId == companyId && uc.IsActive)
            .Select(uc => uc.User)
            .Where(u => !u.IsDeleted && u.IsActive)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<UserEntity>> GetUsersByCompanyAndRoleAsync(
        Guid companyId,
        UserRole role,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Where(uc => uc.CompanyId == companyId && uc.Role == role && uc.IsActive)
            .Select(uc => uc.User)
            .Where(u => !u.IsDeleted && u.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<UserEntity>> GetUsersByDepartmentAsync(
        Guid departmentId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Where(uc => uc.DepartmentId == departmentId && uc.IsActive)
            .Select(uc => uc.User)
            .Where(u => !u.IsDeleted && u.IsActive)
            .ToListAsync(cancellationToken);
    }

    #endregion

    #region Role Management

    public async Task<UserRole?> GetUserRoleInCompanyAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        var userCompany = await _context.UserCompanies.FirstOrDefaultAsync(
            uc => uc.UserId == userId && uc.CompanyId == companyId && uc.IsActive,
            cancellationToken
        );

        return userCompany?.Role;
    }

    public async Task<bool> HasRoleInCompanyAsync(
        Guid userId,
        Guid companyId,
        UserRole role,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.UserCompanies.AnyAsync(
            uc =>
                uc.UserId == userId && uc.CompanyId == companyId && uc.Role == role && uc.IsActive,
            cancellationToken
        );
    }

    public async Task<bool> UpdateUserRoleAsync(
        Guid userId,
        Guid companyId,
        UserRole newRole,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var userCompany = await _context.UserCompanies.FirstOrDefaultAsync(
                uc => uc.UserId == userId && uc.CompanyId == companyId,
                cancellationToken
            );

            if (userCompany == null)
                return false;

            userCompany.Role = newRole;
            userCompany.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "User role updated: {UserId} in company {CompanyId} to {Role}",
                userId,
                companyId,
                newRole
            );
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user role");
            throw;
        }
    }

    #endregion

    #region Pagination & Filtering

    public async Task<(IEnumerable<UserEntity> Users, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? searchTerm = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var query = _context.Users.Where(u => !u.IsDeleted);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm.ToLower();
                query = query.Where(u =>
                    u.Email.ToLower().Contains(search)
                    || u.FirstName.ToLower().Contains(search)
                    || u.LastName.ToLower().Contains(search)
                );
            }

            if (isActive.HasValue)
            {
                query = query.Where(u => u.IsActive == isActive.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var users = await query
                .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(u => u.UserCompanies)
                .ToListAsync(cancellationToken);

            return (users, totalCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged users");
            throw;
        }
    }

    public async Task<(IEnumerable<UserEntity> Users, int TotalCount)> GetPagedByCompanyAsync(
        Guid companyId,
        int page,
        int pageSize,
        string? searchTerm = null,
        UserRole? role = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var query = _context
                .UserCompanies.Where(uc => uc.CompanyId == companyId && uc.IsActive)
                .Select(uc => uc.User)
                .Where(u => !u.IsDeleted);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm.ToLower();
                query = query.Where(u =>
                    u.Email.ToLower().Contains(search)
                    || u.FirstName.ToLower().Contains(search)
                    || u.LastName.ToLower().Contains(search)
                );
            }

            if (role.HasValue)
            {
                query = query.Where(u =>
                    u.UserCompanies.Any(uc => uc.CompanyId == companyId && uc.Role == role.Value)
                );
            }

            if (isActive.HasValue)
            {
                query = query.Where(u => u.IsActive == isActive.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var users = await query
                .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(u => u.UserCompanies.Where(uc => uc.CompanyId == companyId))
                .ToListAsync(cancellationToken);

            return (users, totalCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged users by company");
            throw;
        }
    }

    #endregion

    #region Statistics

    public async Task<int> GetTotalUsersCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Users.CountAsync(u => !u.IsDeleted, cancellationToken);
    }

    public async Task<int> GetActiveUsersCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Users.CountAsync(u => !u.IsDeleted && u.IsActive, cancellationToken);
    }

    public async Task<int> GetUsersByCompanyCountAsync(
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Where(uc => uc.CompanyId == companyId && uc.IsActive)
            .Select(uc => uc.UserId)
            .Distinct()
            .CountAsync(cancellationToken);
    }

    public async Task<Dictionary<UserRole, int>> GetUsersCountByRoleAsync(
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Where(uc => uc.CompanyId == companyId && uc.IsActive)
            .GroupBy(uc => uc.Role)
            .Select(g => new { Role = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Role, x => x.Count, cancellationToken);
    }

    #endregion

    #region Bulk Operations

    public async Task<IEnumerable<UserEntity>> AddRangeAsync(
        IEnumerable<UserEntity> users,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var usersList = users.ToList();
            foreach (var user in usersList)
            {
                user.CreatedAt = DateTime.UtcNow;
            }

            await _context.Users.AddRangeAsync(usersList, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Bulk user creation: {Count} users", usersList.Count);
            return usersList;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in bulk user creation");
            throw;
        }
    }

    public async Task<bool> UpdateRangeAsync(
        IEnumerable<UserEntity> users,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var usersList = users.ToList();
            foreach (var user in usersList)
            {
                user.UpdatedAt = DateTime.UtcNow;
            }

            _context.Users.UpdateRange(usersList);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Bulk user update: {Count} users", usersList.Count);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in bulk user update");
            throw;
        }
    }

    public async Task<bool> DeleteRangeAsync(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var users = await _context
                .Users.Where(u => ids.Contains(u.Id))
                .ToListAsync(cancellationToken);

            _context.Users.RemoveRange(users);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Bulk user deletion: {Count} users", users.Count);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in bulk user deletion");
            throw;
        }
    }

    #endregion

    #region Activity Tracking

    public async Task<bool> UpdateLastLoginAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var user = await _context.Users.FindAsync(new object[] { userId }, cancellationToken);
            if (user == null)
                return false;

            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating last login for user: {UserId}", userId);
            throw;
        }
    }

    public async Task<IEnumerable<UserEntity>> GetRecentlyActiveUsersAsync(
        int days,
        CancellationToken cancellationToken = default
    )
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-days);
        return await _context
            .Users.Where(u => !u.IsDeleted && u.LastLoginAt >= cutoffDate)
            .OrderByDescending(u => u.LastLoginAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<UserEntity>> GetInactiveUsersAsync(
        int days,
        CancellationToken cancellationToken = default
    )
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-days);
        return await _context
            .Users.Where(u =>
                !u.IsDeleted && u.IsActive && (u.LastLoginAt == null || u.LastLoginAt < cutoffDate)
            )
            .OrderBy(u => u.LastLoginAt)
            .ToListAsync(cancellationToken);
    }

    #endregion
}
