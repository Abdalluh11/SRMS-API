using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.PaymentMethodCore.Queries.Results;

namespace SRMS.Core.Features.PaymentMethodCore.Queries.Models;

public sealed class GetPaymentMethodsQuery : IRequest<Response<PaymentMethodResponse>>
{
}
