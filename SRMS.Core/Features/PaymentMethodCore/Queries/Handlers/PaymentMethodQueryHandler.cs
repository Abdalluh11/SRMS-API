using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.PaymentMethodCore.Queries.Models;
using SRMS.Core.Features.PaymentMethodCore.Queries.Results;
using SRMS.Core.Resources;
using SRMS.Service.Abstracts;

namespace SRMS.Core.Features.PaymentMethodCore.Queries.Handlers;

public sealed class PaymentMethodQueryHandler(
    IStringLocalizer<SharedResources> stringLocalizer,
    IPaymentMethodService paymentMethodService)
    : ResponseHandler(stringLocalizer),
      IRequestHandler<GetPaymentMethodsQuery, Response<PaymentMethodResponse>>
{
    public async Task<Response<PaymentMethodResponse>> Handle(
        GetPaymentMethodsQuery request,
        CancellationToken cancellationToken)
    {
        var paymentMethods = await paymentMethodService.GetPaymentMethodListAsync();
        var response = paymentMethods
            .Select(method => new PaymentMethodResponse
            {
                Id = method.Id,
                Name = method.Name,
                ImageUrl = method.ImageUrl
            })
            .ToList();

        return Success(response);
    }
}
