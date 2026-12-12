using MediatR;
using SRMS.Core.Bases;

namespace SRMS.Core.Features.EmployeeCore.Commands.Models;

public sealed record DeleteEmployeeCommand(int Id) : IRequest<Response<string>>;
