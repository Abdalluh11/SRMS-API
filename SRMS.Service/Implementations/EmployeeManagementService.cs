using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SRMS.Data.DTOs;
using SRMS.Data.Entities.Identity;
using SRMS.Infrustructure.Context;
using SRMS.Service.Abstracts;

namespace SRMS.Service.Implementations;

public sealed class EmployeeManagementService : IEmployeeManagementService
{
    private readonly SRMSDbContext _dbContext;
    private readonly UserManager<User> _userManager;

    public EmployeeManagementService(SRMSDbContext dbContext, UserManager<User> userManager)
    {
        _dbContext = dbContext;
        _userManager = userManager;
    }

    public async Task<string> UpdateAsync(UpdateEmployeeData request, CancellationToken cancellationToken)
    {
        var employee = await _dbContext.Employees
            .SingleOrDefaultAsync(item => item.Id == request.Id, cancellationToken);
        var user = await _dbContext.Users
            .SingleOrDefaultAsync(item => item.Id == request.Id, cancellationToken);
        var party = await _dbContext.Parties
            .SingleOrDefaultAsync(item => item.Id == request.Id && item.PartyType == "Employee", cancellationToken);

        if (employee is null || user is null || party is null)
            return "NotFound";

        if (!await _dbContext.DepartmentEmployees
                .AnyAsync(item => item.Id == request.DepartmentId, cancellationToken))
            return "DepartmentNotFound";

        var normalizedUserName = _userManager.NormalizeName(request.UserName.Trim());
        if (await _userManager.Users.AnyAsync(
                item => item.Id != request.Id && item.NormalizedUserName == normalizedUserName,
                cancellationToken))
            return "UserNameExists";

        var normalizedEmail = _userManager.NormalizeEmail(request.Email.Trim());
        if (await _userManager.Users.AnyAsync(
                item => item.Id != request.Id && item.NormalizedEmail == normalizedEmail,
                cancellationToken))
            return "EmailExists";

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        user.UserName = request.UserName.Trim();
        user.NormalizedUserName = normalizedUserName;
        user.Email = request.Email.Trim();
        user.NormalizedEmail = normalizedEmail;
        user.PhoneNumber = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
        user.IsActive = request.IsActive;
        user.UpdatedAt = DateTime.UtcNow;
        user.UpdatedBy = "System";

        party.FirstName = request.FirstName.Trim();
        party.MiddleName = request.MiddleName?.Trim() ?? string.Empty;
        party.LastName = request.LastName.Trim();
        party.UpdatedAt = DateTime.UtcNow;
        party.UpdatedBy = "System";

        employee.Salary = request.Salary;
        employee.DepartmentId = request.DepartmentId;
        employee.UpdatedAt = DateTime.UtcNow;
        employee.UpdatedBy = "System";

        var phone = await _dbContext.PartiesPhones
            .Where(item => item.PartyId == request.Id)
            .OrderBy(item => item.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (phone is null)
        {
            _dbContext.PartiesPhones.Add(new SRMS.Data.Entities.PartiesPhone
            {
                PartyId = request.Id,
                Phone = string.IsNullOrWhiteSpace(request.Phone) ? string.Empty : request.Phone.Trim()
            });
        }
        else
        {
            phone.Phone = string.IsNullOrWhiteSpace(request.Phone) ? string.Empty : request.Phone.Trim();
            phone.UpdatedAt = DateTime.UtcNow;
            phone.UpdatedBy = "System";
        }

        var identityResult = await _userManager.UpdateAsync(user);
        if (!identityResult.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            return string.Join(" ", identityResult.Errors.Select(error => error.Description));
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return "Success";
    }

    public async Task<string> SoftDeleteAsync(int employeeId, CancellationToken cancellationToken)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable, cancellationToken);

        var employee = await _dbContext.Employees
            .SingleOrDefaultAsync(item => item.Id == employeeId, cancellationToken);
        var user = await _dbContext.Users
            .SingleOrDefaultAsync(item => item.Id == employeeId, cancellationToken);

        if (employee is null || user is null)
            return "NotFound";

        var account = await _dbContext.Accounts
            .SingleOrDefaultAsync(item => item.Id == employee.AccountId, cancellationToken);
        if (account is null || !account.Balance.HasValue)
            return "AccountBalanceUnavailable";
        if (account.Balance.Value != 0m)
            return "AccountBalanceNotZero";

        employee.IsDeleted = true;
        employee.DeletedAt = DateTime.UtcNow;
        employee.DeletedBy = "System";

        user.IsActive = false;
        user.IsDeleted = true;
        user.DeletedAt = DateTime.UtcNow;
        user.DeletedBy = "System";

        // لا تُحذف الجهة أو الحساب أو سجلات الموظف الفرعية؛ قد تشير إليها بيانات تاريخية.
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return "Success";
    }
}
