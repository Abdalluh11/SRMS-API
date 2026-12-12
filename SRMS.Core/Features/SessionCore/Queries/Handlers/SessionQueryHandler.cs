using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.SessionCore.Queries.Models;
using SRMS.Core.Features.SessionCore.Queries.Responses;
using SRMS.Core.Resources;
using SRMS.Infrustructure.Context;

namespace SRMS.Core.Features.SessionCore.Queries.Handlers
{
    public sealed class SessionQueryHandler : ResponseHandler,
        IRequestHandler<GetAllSessionQuery, Response<GetAllSessionResponse>>
    {
        private readonly SRMSDbContext _dbContext;

        public SessionQueryHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            SRMSDbContext dbContext) : base(stringLocalizer)
        {
            _dbContext = dbContext;
        }

        public async Task<Response<GetAllSessionResponse>> Handle(GetAllSessionQuery request, CancellationToken cancellationToken)
        {
            var sessions = await (
                from session in _dbContext.Sessions.AsNoTracking()
                join user in _dbContext.UsersApplication.AsNoTracking()
                    on session.Id equals user.Id
                where user.SystemUser == "Session" && !user.IsDeleted
                orderby session.Id
                select new GetAllSessionResponse
                {
                    Id = session.Id,
                    UserId = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    userType = user.SystemUser,
                    IsActive = user.IsActive,
                    RoleName = _dbContext.RolesApp
                        .Where(role => user.RoleId != null && role.Id == user.RoleId.Value)
                        .Select(role => role.Name)
                        .FirstOrDefault(),
                    TableNumber = session.TableNumber,
                    FeedbackSourceId = session.FeedbackSourceId,
                    Status = session.Status,
                    CreatedAt = session.CreatedAt
                }).ToListAsync(cancellationToken);

            return Success(sessions);
        }
    }
}
