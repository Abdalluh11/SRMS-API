using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.ApplicationUser.Commands.Models;
using SRMS.Core.Features.SessionCore.Commands.Models;
using SRMS.Core.Resources;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Infrustructure.Context;

namespace SRMS.Core.Features.SessionCore.Commands.Handlers;

public sealed class SessionCommandHandler : ResponseHandler,
    IRequestHandler<CreateSessionCommand, Response<string>>,
    IRequestHandler<UpdateSessionCommand, Response<string>>,
    IRequestHandler<DeleteSessionCommand, Response<string>>
{
    private readonly SRMSDbContext _dbContext;
    private readonly ISender _sender;
    private readonly RoleManager<Role> _roleManager;
    private readonly UserManager<User> _userManager;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public SessionCommandHandler(
        IStringLocalizer<SharedResources> localizer,
        SRMSDbContext dbContext,
        ISender sender,
        RoleManager<Role> roleManager,
        UserManager<User> userManager) : base(localizer)
    {
        _dbContext = dbContext;
        _sender = sender;
        _roleManager = roleManager;
        _userManager = userManager;
        _localizer = localizer;
    }

    public async Task<Response<string>> Handle(CreateSessionCommand request, CancellationToken cancellationToken)
    {
        var sessionRole = await _roleManager.FindByNameAsync("Session");
        if (sessionRole is null)
        {
            return BadRequest<string>(_localizer[SharedResourcesKeys.RoleNotExist]);
        }

        // Reuse the established account-creation flow; it creates the User first,
        // then creates Session with the same User.Id and a new FeedbackSource.
        return await _sender.Send(new AddUserCommand
        {
            UserName = request.UserName.Trim(),
            Email = request.Email.Trim(),
            Password = request.Password,
            ConfirmPassword = request.ConfirmPassword,
            UserType = "Session",
            roleId = sessionRole.Id,
            TableNumber = request.TableNumber.Trim()
        }, cancellationToken);
    }

    public async Task<Response<string>> Handle(UpdateSessionCommand request, CancellationToken cancellationToken)
    {
        var session = await _dbContext.Sessions
            .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);
        var user = await _userManager.FindByIdAsync(request.Id.ToString());

        if (session is null || user is null || user.SystemUser != "Session")
        {
            return NotFound<string>(_localizer[SharedResourcesKeys.NotFound]);
        }

        // A session's sales identity remains stable: only its table/session flags
        // are changed; username, email, password, role and FeedbackSource are untouched.
        session.TableNumber = request.TableNumber.Trim();
        session.Status = request.Status;
        session.UpdatedAt = DateTime.UtcNow;
        user.IsActive = request.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Updated<string>(_localizer[SharedResourcesKeys.Updated]);
    }

    public async Task<Response<string>> Handle(DeleteSessionCommand request, CancellationToken cancellationToken)
    {
        var session = await _dbContext.Sessions
            .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

        if (session is null)
        {
            return NotFound<string>(_localizer[SharedResourcesKeys.NotFound]);
        }

        var user = await _userManager.FindByIdAsync(session.Id.ToString());
        if (user is not null && user.SystemUser != "Session")
        {
            return BadRequest<string>(_localizer[SharedResourcesKeys.BadRequest]);
        }

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        session.IsDeleted = true;
        session.DeletedAt = DateTime.UtcNow;
        session.DeletedBy = "System";
        await _dbContext.SaveChangesAsync(cancellationToken);

        if (user is not null)
        {
            // Delete the linked account as requested. The FeedbackSource is deliberately
            // retained so existing feedback/source references are not altered.
            var deleteResult = await _userManager.DeleteAsync(user);
            if (!deleteResult.Succeeded)
            {
                await transaction.RollbackAsync(cancellationToken);
                return BadRequest<string>(_localizer[SharedResourcesKeys.DeletedFailed]);
            }
        }

        await transaction.CommitAsync(cancellationToken);
        return Deleted<string>(_localizer[SharedResourcesKeys.Deleted]);
    }
}
