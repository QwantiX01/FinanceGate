using FinanceGate.Application.Interfaces.User;
using FinanceGate.Core.Entities;
using FinanceGate.Core.Enums;
using FinanceGate.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FinanceGate.Infrastructure.Data.Repositories;

public class UserCompanyRepository : IUserCompanyRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UserCompanyRepository> _logger;

    public UserCompanyRepository(
        ApplicationDbContext context,
        ILogger<UserCompanyRepository> logger
    )
    {
        _context = context;
        _logger = logger;
    }

    #region Basic CRUD

    public async Task<UserCompany?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Include(uc => uc.User)
            .Include(uc => uc.Company)
            .Include(uc => uc.Department)
            .FirstOrDefaultAsync(uc => uc.Id == id, cancellationToken);
    }

    public async Task<UserCompany?> GetByUserAndCompanyAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Include(uc => uc.User)
            .Include(uc => uc.Company)
            .Include(uc => uc.Department)
            .FirstOrDefaultAsync(
                uc => uc.UserId == userId && uc.CompanyId == companyId,
                cancellationToken
            );
    }

    public async Task<UserCompany> AddAsync(
        UserCompany userCompany,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            userCompany.CreatedAt = DateTime.UtcNow;
            userCompany.JoinedAt = DateTime.UtcNow;

            await _context.UserCompanies.AddAsync(userCompany, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "User {UserId} added to company {CompanyId} with role {Role}",
                userCompany.UserId,
                userCompany.CompanyId,
                userCompany.Role
            );

            return userCompany;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding user to company");
            throw;
        }
    }

    public async Task<UserCompany> UpdateAsync(
        UserCompany userCompany,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            userCompany.UpdatedAt = DateTime.UtcNow;
            _context.UserCompanies.Update(userCompany);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("UserCompany {Id} updated", userCompany.Id);
            return userCompany;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user company relationship");
            throw;
        }
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var userCompany = await _context.UserCompanies.FindAsync(
                new object[] { id },
                cancellationToken
            );
            if (userCompany == null)
                return false;

            _context.UserCompanies.Remove(userCompany);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("UserCompany {Id} deleted", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user company relationship");
            throw;
        }
    }

    public async Task<bool> RemoveUserFromCompanyAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var userCompany = await GetByUserAndCompanyAsync(userId, companyId, cancellationToken);
            if (userCompany == null)
                return false;

            userCompany.IsActive = false;
            userCompany.LeftAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "User {UserId} removed from company {CompanyId}",
                userId,
                companyId
            );
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing user from company");
            throw;
        }
    }

    #endregion

    #region Queries

    public async Task<bool> ExistsAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.UserCompanies.AnyAsync(
            uc => uc.UserId == userId && uc.CompanyId == companyId,
            cancellationToken
        );
    }

    public async Task<IEnumerable<UserCompany>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Include(uc => uc.Company)
            .Include(uc => uc.Department)
            .Where(uc => uc.UserId == userId)
            .OrderByDescending(uc => uc.IsActive)
            .ThenBy(uc => uc.Company.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<UserCompany>> GetByCompanyIdAsync(
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Include(uc => uc.User)
            .Include(uc => uc.Department)
            .Where(uc => uc.CompanyId == companyId && uc.IsActive)
            .OrderBy(uc => uc.User.FirstName)
            .ThenBy(uc => uc.User.LastName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<UserCompany>> GetByDepartmentIdAsync(
        Guid departmentId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Include(uc => uc.User)
            .Include(uc => uc.Company)
            .Where(uc => uc.DepartmentId == departmentId && uc.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<UserCompany>> GetByRoleAsync(
        Guid companyId,
        UserRole role,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Include(uc => uc.User)
            .Include(uc => uc.Department)
            .Where(uc => uc.CompanyId == companyId && uc.Role == role && uc.IsActive)
            .ToListAsync(cancellationToken);
    }

    #endregion

    #region Invitation

    public async Task<UserCompany?> GetByInvitationTokenAsync(
        string token,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Include(uc => uc.User)
            .Include(uc => uc.Company)
            .Include(uc => uc.Department)
            .FirstOrDefaultAsync(uc => uc.InvitationToken == token, cancellationToken);
    }

    public async Task<bool> AcceptInvitationAsync(
        string token,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var userCompany = await GetByInvitationTokenAsync(token, cancellationToken);
            if (userCompany == null)
                return false;

            userCompany.InvitationAcceptedAt = DateTime.UtcNow;
            userCompany.InvitationToken = null;
            userCompany.IsActive = true;
            userCompany.JoinedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Invitation accepted: User {UserId} joined company {CompanyId}",
                userCompany.UserId,
                userCompany.CompanyId
            );

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error accepting invitation");
            throw;
        }
    }

    public async Task<bool> RejectInvitationAsync(
        string token,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var userCompany = await GetByInvitationTokenAsync(token, cancellationToken);
            if (userCompany == null)
                return false;

            _context.UserCompanies.Remove(userCompany);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Invitation rejected and removed");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting invitation");
            throw;
        }
    }

    public async Task<IEnumerable<UserCompany>> GetPendingInvitationsAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Include(uc => uc.Company)
            .Where(uc =>
                uc.UserId == userId && uc.InvitationToken != null && uc.InvitationAcceptedAt == null
            )
            .OrderByDescending(uc => uc.InvitationSentAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<UserCompany>> GetPendingInvitationsByCompanyAsync(
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Include(uc => uc.User)
            .Where(uc =>
                uc.CompanyId == companyId
                && uc.InvitationToken != null
                && uc.InvitationAcceptedAt == null
            )
            .OrderByDescending(uc => uc.InvitationSentAt)
            .ToListAsync(cancellationToken);
    }

    #endregion

    #region Role Management

    public async Task<bool> UpdateRoleAsync(
        Guid userId,
        Guid companyId,
        UserRole newRole,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var userCompany = await GetByUserAndCompanyAsync(userId, companyId, cancellationToken);
            if (userCompany == null)
                return false;

            var oldRole = userCompany.Role;
            userCompany.Role = newRole;
            userCompany.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "User {UserId} role changed from {OldRole} to {NewRole} in company {CompanyId}",
                userId,
                oldRole,
                newRole,
                companyId
            );

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user role");
            throw;
        }
    }

    public async Task<UserRole?> GetUserRoleAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        var userCompany = await GetByUserAndCompanyAsync(userId, companyId, cancellationToken);
        return userCompany?.Role;
    }

    public async Task<bool> HasRoleAsync(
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

    #endregion

    #region Department Assignment

    public async Task<bool> AssignToDepartmentAsync(
        Guid userId,
        Guid companyId,
        Guid departmentId,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var userCompany = await GetByUserAndCompanyAsync(userId, companyId, cancellationToken);
            if (userCompany == null)
                return false;

            userCompany.DepartmentId = departmentId;
            userCompany.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "User {UserId} assigned to department {DepartmentId}",
                userId,
                departmentId
            );
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning user to department");
            throw;
        }
    }

    public async Task<bool> RemoveFromDepartmentAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var userCompany = await GetByUserAndCompanyAsync(userId, companyId, cancellationToken);
            if (userCompany == null)
                return false;

            userCompany.DepartmentId = null;
            userCompany.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "User {UserId} removed from department in company {CompanyId}",
                userId,
                companyId
            );
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing user from department");
            throw;
        }
    }

    public async Task<Guid?> GetUserDepartmentAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        var userCompany = await GetByUserAndCompanyAsync(userId, companyId, cancellationToken);
        return userCompany?.DepartmentId;
    }

    #endregion

    #region Status Management

    public async Task<bool> ActivateAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var userCompany = await GetByUserAndCompanyAsync(userId, companyId, cancellationToken);
            if (userCompany == null)
                return false;

            userCompany.IsActive = true;
            userCompany.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "User {UserId} activated in company {CompanyId}",
                userId,
                companyId
            );
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating user");
            throw;
        }
    }

    public async Task<bool> DeactivateAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var userCompany = await GetByUserAndCompanyAsync(userId, companyId, cancellationToken);
            if (userCompany == null)
                return false;

            userCompany.IsActive = false;
            userCompany.LeftAt = DateTime.UtcNow;
            userCompany.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "User {UserId} deactivated in company {CompanyId}",
                userId,
                companyId
            );
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating user");
            throw;
        }
    }

    public async Task<bool> IsActiveAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.UserCompanies.AnyAsync(
            uc => uc.UserId == userId && uc.CompanyId == companyId && uc.IsActive,
            cancellationToken
        );
    }

    #endregion

    #region Statistics

    public async Task<int> GetActiveUsersCountAsync(
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Where(uc => uc.CompanyId == companyId && uc.IsActive)
            .CountAsync(cancellationToken);
    }

    public async Task<int> GetUsersCountByRoleAsync(
        Guid companyId,
        UserRole role,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Where(uc => uc.CompanyId == companyId && uc.Role == role && uc.IsActive)
            .CountAsync(cancellationToken);
    }

    public async Task<Dictionary<UserRole, int>> GetRoleDistributionAsync(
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

    public async Task<int> GetPendingInvitationsCountAsync(
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .UserCompanies.Where(uc =>
                uc.CompanyId == companyId
                && uc.InvitationToken != null
                && uc.InvitationAcceptedAt == null
            )
            .CountAsync(cancellationToken);
    }

    #endregion

    #region Bulk Operations

    public async Task<IEnumerable<UserCompany>> AddRangeAsync(
        IEnumerable<UserCompany> userCompanies,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var userCompaniesList = userCompanies.ToList();
            foreach (var userCompany in userCompaniesList)
            {
                userCompany.CreatedAt = DateTime.UtcNow;
                userCompany.JoinedAt = DateTime.UtcNow;
            }

            await _context.UserCompanies.AddRangeAsync(userCompaniesList, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Bulk user company creation: {Count} relationships",
                userCompaniesList.Count
            );
            return userCompaniesList;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in bulk user company creation");
            throw;
        }
    }

    public async Task<bool> RemoveRangeAsync(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var userCompanies = await _context
                .UserCompanies.Where(uc => ids.Contains(uc.Id))
                .ToListAsync(cancellationToken);

            _context.UserCompanies.RemoveRange(userCompanies);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Bulk user company deletion: {Count} relationships",
                userCompanies.Count
            );
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in bulk user company deletion");
            throw;
        }
    }

    #endregion
}
