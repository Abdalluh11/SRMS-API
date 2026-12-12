using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.EmployeeCore.Queries.Responses;

namespace SRMS.Core.Features.EmployeeCore.Queries.Models;

public sealed record GetEmployeeByIdQuery(int Id) : IRequest<Response<GetAllEmployeeResponse>>;
