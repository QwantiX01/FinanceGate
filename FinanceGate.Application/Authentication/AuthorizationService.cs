using FinanceGate.Application.Interfaces.Authentication;
using FinanceGate.Application.Interfaces.Budget;
using FinanceGate.Application.Interfaces.Company;
using FinanceGate.Application.Interfaces.Expense;
using FinanceGate.Core.Enums;
using Microsoft.Extensions.Logging;

namespace FinanceGate.Infrastructure.Services.Authentication;

public class AuthorizationService : IAuthorizationService
{
    private readonly ICompanyRepository _companyRepository;
    private readonly IPermissionService _permissionService;
    private readonly IExpenseRepository _expenseRepository;
    private readonly IBudgetRepository _budgetRepository;
    private readonly ILogger<AuthorizationService> _logger;

    private static readonly Dictionary<UserRole, int> RoleHierarchy = new()
    {
        { UserRole.Employee, 1 },
        { UserRole.DepartmentManager, 2 },
        { UserRole.FinancialDirector, 3 },
        { UserRole.Owner, 4 },
        { UserRole.SuperAdmin, 5 },
    };

    public AuthorizationService(
        ICompanyRepository companyRepository,
        IPermissionService permissionService,
        IExpenseRepository expenseRepository,
        IBudgetRepository budgetRepository,
        ILogger<AuthorizationService> logger
    )
    {
        _companyRepository = companyRepository;
        _permissionService = permissionService;
        _expenseRepository = expenseRepository;
        _budgetRepository = budgetRepository;
        _logger = logger;
    }

    public async Task<bool> HasRoleAsync(
        Guid userId,
        Guid companyId,
        UserRole role,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var userRole = await GetUserRoleAsync(userId, companyId, cancellationToken);
            if (!userRole.HasValue)
                return false;

            // Check if user's role is equal or higher in hierarchy
            return RoleHierarchy[userRole.Value] >= RoleHierarchy[role];
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error checking role for user {UserId} in company {CompanyId}",
                userId,
                companyId
            );
            return false;
        }
    }

    public async Task<bool> HasAnyRoleAsync(
        Guid userId,
        Guid companyId,
        UserRole[] roles,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var userRole = await GetUserRoleAsync(userId, companyId, cancellationToken);
            if (!userRole.HasValue)
                return false;

            return roles.Any(role => RoleHierarchy[userRole.Value] >= RoleHierarchy[role]);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error checking roles for user {UserId} in company {CompanyId}",
                userId,
                companyId
            );
            return false;
        }
    }

    public async Task<bool> HasPermissionAsync(
        Guid userId,
        Guid companyId,
        string permission,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var userPermissions = await GetUserPermissionsAsync(
                userId,
                companyId,
                cancellationToken
            );
            return userPermissions.Contains(permission);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error checking permission {Permission} for user {UserId}",
                permission,
                userId
            );
            return false;
        }
    }

    public async Task<UserRole?> GetUserRoleAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var userCompany = await _companyRepository.GetUserCompanyAsync(
                userId,
                companyId,
                cancellationToken
            );
            return userCompany?.Role;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error getting role for user {UserId} in company {CompanyId}",
                userId,
                companyId
            );
            return null;
        }
    }

    public async Task<IEnumerable<string>> GetUserPermissionsAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var userRole = await GetUserRoleAsync(userId, companyId, cancellationToken);
            if (!userRole.HasValue)
                return Enumerable.Empty<string>();

            return _permissionService.GetPermissionsForRole(userRole.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting permissions for user {UserId}", userId);
            return Enumerable.Empty<string>();
        }
    }

    public async Task<bool> CanAccessDepartmentAsync(
        Guid userId,
        Guid companyId,
        Guid departmentId,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var userRole = await GetUserRoleAsync(userId, companyId, cancellationToken);
            if (!userRole.HasValue)
                return false;

            // SuperAdmin, Owner, and FinancialDirector can access all departments
            if (userRole.Value >= UserRole.FinancialDirector)
                return true;

            // DepartmentManager can access only their department
            if (userRole.Value == UserRole.DepartmentManager)
            {
                var userCompany = await _companyRepository.GetUserCompanyAsync(
                    userId,
                    companyId,
                    cancellationToken
                );
                return userCompany?.DepartmentId == departmentId;
            }

            // Employee can access only their department
            var employeeCompany = await _companyRepository.GetUserCompanyAsync(
                userId,
                companyId,
                cancellationToken
            );
            return employeeCompany?.DepartmentId == departmentId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking department access for user {UserId}", userId);
            return false;
        }
    }

    public async Task<bool> CanApproveExpenseAsync(
        Guid userId,
        Guid expenseId,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var expense = await _expenseRepository.GetByIdAsync(expenseId, cancellationToken);
            if (expense == null)
                return false;

            var userRole = await GetUserRoleAsync(userId, expense.CompanyId, cancellationToken);
            if (!userRole.HasValue)
                return false;

            // Check approval workflow based on amount and role
            return expense.Amount switch
            {
                < 1000 => false, // Auto-approved
                < 5000 => userRole.Value >= UserRole.DepartmentManager,
                < 20000 => userRole.Value >= UserRole.FinancialDirector,
                _ => userRole.Value >= UserRole.Owner,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error checking approval permission for expense {ExpenseId}",
                expenseId
            );
            return false;
        }
    }

    public async Task<bool> CanManageBudgetAsync(
        Guid userId,
        Guid budgetId,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var budget = await _budgetRepository.GetByIdAsync(budgetId, cancellationToken);
            if (budget == null)
                return false;

            var userRole = await GetUserRoleAsync(userId, budget.CompanyId, cancellationToken);
            if (!userRole.HasValue)
                return false;

            // Only FinancialDirector and above can manage budgets
            return userRole.Value >= UserRole.FinancialDirector;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error checking budget management permission for budget {BudgetId}",
                budgetId
            );
            return false;
        }
    }
}
