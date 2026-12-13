using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.OrderMenuCore.Queries.Models;
using SRMS.Core.Features.OrderMenuCore.Queries.Responses;
using SRMS.Core.Resources;
using SRMS.Infrustructure.Abstracts;

namespace SRMS.Core.Features.OrderMenuCore.Queries.Handlers;

public sealed class GetMenuOrderPaymentOptionsQueryHandler(
    IStringLocalizer<SharedResources> stringLocalizer,
    ISystemRepositoryManager repositories)
    : ResponseHandler(stringLocalizer),
      IRequestHandler<GetMenuOrderPaymentOptionsQuery, Response<MenuOrderPaymentOptionResponse>>
{
    public async Task<Response<MenuOrderPaymentOptionResponse>> Handle(
        GetMenuOrderPaymentOptionsQuery request,
        CancellationToken cancellationToken)
    {
        var source = request.Source?.Trim().ToLowerInvariant();
        if (source is not ("cashier" or "session" or "online"))
        {
            return BadRequest<MenuOrderPaymentOptionResponse>(Localize(SharedResourcesKeys.MenuOrderInvalidSource));
        }

        var options = new List<MenuOrderPaymentOptionResponse>();
        var banks = await repositories.bankRepository.GetActiveBanksForMenuOrderAsync();
        options.AddRange(banks
            .Where(bank => bank.BankId.HasValue && bank.PaymentMethodId.HasValue)
            .Select(bank => new MenuOrderPaymentOptionResponse
            {
                Id = $"bank:{bank.BankId!.Value}",
                Kind = "bank",
                Name = bank.Name?.Trim() ?? string.Empty,
                BankId = bank.BankId,
                PaymentMethodId = bank.PaymentMethodId,
                ImageUrl = bank.Image
            })
            .Where(option => !string.IsNullOrWhiteSpace(option.Name)));

        if (source == "online")
        {
            options.Add(new MenuOrderPaymentOptionResponse
            {
                Id = "delivery-on-delivery",
                Kind = "delivery",
                Name = "الدفع عند التوصيل"
            });

            return Success(options);
        }

        var now = DateTime.Now;
        var assignments = await repositories.posCashierRepository.GetEntityListAsync();
        var activeAssignments = assignments
            .Where(assignment =>
                !assignment.IsDeleted &&
                (!assignment.StartDate.HasValue || assignment.StartDate.Value <= now) &&
                (!assignment.EndDate.HasValue || assignment.EndDate.Value >= now))
            .ToList();

        IEnumerable<int> selectedPosIds;
        int? defaultPosId = null;
        if (source == "session")
        {
            selectedPosIds = activeAssignments
                .Select(assignment => assignment.PosId)
                .Distinct()
                .ToArray();
        }
        else
        {
            var currentAssignment = request.CurrentUserId.HasValue
                ? activeAssignments
                    .Where(assignment => assignment.CashierId == request.CurrentUserId.Value)
                    .OrderByDescending(assignment => assignment.StartDate ?? DateTime.MinValue)
                    .FirstOrDefault()
                : null;

            defaultPosId = currentAssignment?.PosId;
            selectedPosIds = defaultPosId.HasValue ? new[] { defaultPosId.Value } : Array.Empty<int>();
        }

        if (selectedPosIds.Any())
        {
            var selectedIds = selectedPosIds.ToHashSet();
            var pointOfSales = await repositories.posSaleRepository.GetEntityListAsync();
            options.AddRange(pointOfSales
                .Where(pos => !pos.IsDeleted && selectedIds.Contains(pos.Id) && !string.IsNullOrWhiteSpace(pos.Description))
                .OrderBy(pos => pos.Description)
                .Select(pos => new MenuOrderPaymentOptionResponse
                {
                    Id = $"pos:{pos.Id}",
                    Kind = "pos",
                    Name = pos.Description.Trim(),
                    PosId = pos.Id,
                    PaymentMethodId = pos.PaymentMethodId,
                    IsDefault = source == "cashier" && pos.Id == defaultPosId
                }));
        }

        return Success(options);
    }
}
