using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.ApplicationUser.Queries.Results;
using SRMS.Data.DTOs;
using SRMS.Data.Entities.ViewModels;


namespace SRMS.Core.Features.ApplicationUser.Queries.Models
{
    public class GetAllUserQuery: IRequest<Response<UserViewResponse>>
    {

    }
}
