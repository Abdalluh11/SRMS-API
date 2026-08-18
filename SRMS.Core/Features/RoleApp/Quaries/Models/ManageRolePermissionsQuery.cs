using MediatR;
using SRMS.Core.Bases;
using SRMS.Data.Results;

namespace SRMS.Core.Features.RoleApp.Quaries.Models
{
    public class ManageRolePermissionsQuery : IRequest<Response<ManagePermissionsResult>>
    {
        public int Id { get; set; }
        public ManageRolePermissionsQuery(int id)
        {
            Id = id;
        }

    }
}
