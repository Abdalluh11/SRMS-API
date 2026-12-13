using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.OrderMenuCore.Commands.Models;
using SRMS.Core.Features.OrderMenuCore.Commands.Responses;
using SRMS.Core.Features.OrderMenuCore.Queries.Models;
using SRMS.Core.Features.OrderMenuCore.Queries.Responses;
using SRMS.Core.Resources;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Abstracts;

namespace SRMS.Core.Features.OrderMenuCore.Commands.Handlers;

public sealed class SimulateMenuOrderPaymentCommandHandler(
    IStringLocalizer<SharedResources> stringLocalizer,
    ISystemRepositoryManager repositories,
    ISender sender)
    : ResponseHandler(stringLocalizer),
      IRequestHandler<SimulateMenuOrderPaymentCommand, Response<SimulatedMenuOrderPaymentResponse>>
{
    private const decimal MaximumPersistableAmount = 999999999999999999m;

    public async Task<Response<SimulatedMenuOrderPaymentResponse>> Handle(
        SimulateMenuOrderPaymentCommand request,
        CancellationToken cancellationToken)
    {
        var source = request.Source?.Trim().ToLowerInvariant();
        if (source is not ("cashier" or "session" or "online"))
        {
            return BadRequest<SimulatedMenuOrderPaymentResponse>(Localize(SharedResourcesKeys.MenuOrderInvalidSource));
        }

        if (request.Items is null || request.Items.Count == 0 || request.Items.Count > 100 ||
            request.Items.Any(item => item is null || item.ProductId <= 0 || item.ProductSizeId <= 0 || item.Quantity is < 1 or > 1000))
        {
            return BadRequest<SimulatedMenuOrderPaymentResponse>(Localize(SharedResourcesKeys.MenuOrderItemsRequired));
        }

        if (request.Payments is null || request.Payments.Count is < 1 or > 2 || request.Payments.Any(payment => payment is null))
        {
            return BadRequest<SimulatedMenuOrderPaymentResponse>(Localize(SharedResourcesKeys.MenuOrderPaymentsRequired));
        }

        var groupedItems = request.Items
            .GroupBy(item => item.ProductSizeId)
            .Select(group => new
            {
                ProductSizeId = group.Key,
                ProductIds = group.Select(item => item.ProductId).Distinct().ToArray(),
                Quantity = group.Sum(item => item.Quantity)
            })
            .ToList();

        if (groupedItems.Any(item => item.ProductIds.Length != 1 || item.Quantity is < 1 or > 1000))
        {
            return BadRequest<SimulatedMenuOrderPaymentResponse>(Localize(SharedResourcesKeys.MenuOrderInvalidItems));
        }

        var sizeIds = groupedItems.Select(item => item.ProductSizeId).ToArray();
        var productSizes = await repositories.productSizeRepository.GetTableNoTracking()
            .Where(size => !size.IsDeleted && sizeIds.Contains(size.Id))
            .ToListAsync(cancellationToken);

        if (productSizes.Count != sizeIds.Length)
        {
            return BadRequest<SimulatedMenuOrderPaymentResponse>(Localize(SharedResourcesKeys.MenuOrderUnavailableProductSize));
        }

        var sizesById = productSizes.ToDictionary(size => size.Id);
        decimal totalAmount = 0;
        var orderLines = new List<OrderProductsize>(groupedItems.Count);
        foreach (var item in groupedItems)
        {
            var size = sizesById[item.ProductSizeId];
            if (size.ProductId != item.ProductIds[0] || !size.BasePrice.HasValue || size.BasePrice.Value < 0)
            {
                return BadRequest<SimulatedMenuOrderPaymentResponse>(Localize(SharedResourcesKeys.MenuOrderInvalidSizePrice));
            }

            var lineAmount = size.BasePrice.Value * item.Quantity;
            totalAmount += lineAmount;
            if (totalAmount > MaximumPersistableAmount)
            {
                return BadRequest<SimulatedMenuOrderPaymentResponse>(Localize(SharedResourcesKeys.MenuOrderAmountPrecisionExceeded));
            }

            orderLines.Add(new OrderProductsize
            {
                ProductSizeId = size.Id,
                Quantity = item.Quantity,
                TotalPrice = lineAmount,
                DiscountAmount = 0,
                StatusProduct = "Pending"
            });
        }

        if (totalAmount <= 0)
        {
            return BadRequest<SimulatedMenuOrderPaymentResponse>(Localize(SharedResourcesKeys.MenuOrderAmountMustBePositive));
        }

        if (request.Payments.Any(payment => string.IsNullOrWhiteSpace(payment.OptionId) || payment.Amount <= 0 ||
                payment.Amount > MaximumPersistableAmount || payment.Amount != decimal.Truncate(payment.Amount)))
        {
            return BadRequest<SimulatedMenuOrderPaymentResponse>(Localize(SharedResourcesKeys.MenuOrderInvalidPaymentAmount));
        }

        if (request.Payments.Select(payment => payment.OptionId).Distinct(StringComparer.Ordinal).Count() != request.Payments.Count)
        {
            return BadRequest<SimulatedMenuOrderPaymentResponse>(Localize(SharedResourcesKeys.MenuOrderDuplicatePaymentOption));
        }

        if (request.Payments.Sum(payment => payment.Amount) != totalAmount)
        {
            return BadRequest<SimulatedMenuOrderPaymentResponse>(Localize(SharedResourcesKeys.MenuOrderPaymentTotalMismatch));
        }

        if (request.Payments.Count == 2 && request.Payments.Select(payment => payment.OptionId.StartsWith("bank:", StringComparison.Ordinal)).Distinct().Count() != 2)
        {
            return BadRequest<SimulatedMenuOrderPaymentResponse>(Localize(SharedResourcesKeys.MenuOrderInvalidSplit));
        }

        var optionsResponse = await sender.Send(new GetMenuOrderPaymentOptionsQuery
        {
            Source = source,
            CurrentUserId = request.CurrentUserId
        }, cancellationToken);

        if (!optionsResponse.Succeeded || optionsResponse.Data is null)
        {
            return BadRequest<SimulatedMenuOrderPaymentResponse>(optionsResponse.Message ??
                Localize(SharedResourcesKeys.MenuOrderPaymentOptionsUnavailable));
        }

        var availableOptions = optionsResponse.Data.ToDictionary(option => option.Id, StringComparer.Ordinal);
        var selectedPayments = new List<(SimulatedMenuOrderPaymentRequest Request, MenuOrderPaymentOptionResponse Option)>();
        foreach (var payment in request.Payments)
        {
            if (!availableOptions.TryGetValue(payment.OptionId, out var option))
            {
                return BadRequest<SimulatedMenuOrderPaymentResponse>(Localize(SharedResourcesKeys.MenuOrderSelectedPaymentUnavailable));
            }

            selectedPayments.Add((payment, option));
        }

        var paidAmount = selectedPayments
            .Where(payment => payment.Option.Kind != "delivery")
            .Sum(payment => payment.Request.Amount);
        var dueAmount = totalAmount - paidAmount;
        var hasSimulatedBankPayment = selectedPayments.Any(payment => payment.Option.Kind == "bank");
        var hasDeliveryPayment = selectedPayments.Any(payment => payment.Option.Kind == "delivery");
        var paymentStatus = hasDeliveryPayment
            ? paidAmount > 0 ? "PartiallyPaid" : "Pending"
            : "Paid";
        var simulationReference = hasSimulatedBankPayment
            ? $"SIM-{Guid.NewGuid():N}".ToUpperInvariant()
            : null;
        var now = DateTime.UtcNow;
        var createdBy = request.CurrentUserId?.ToString() ?? "system";

        var order = new OrderMenu
        {
            CreatedAt = now,
            CreatedBy = createdBy,
            IsDeleted = false,
            OrderDate = now,
            OrderType = source,
            Status = "Pending",
            PaymentStatus = paymentStatus,
            IsPaymentSimulated = hasSimulatedBankPayment,
            DeliveryPersonId = null,
            TotalAmount = totalAmount,
            DiscountAmount = 0,
            NetAmount = totalAmount
        };

        using var transaction = repositories.orderMenuRepository.BeginTransaction();
        try
        {
            await repositories.orderMenuRepository.AddAsync(order);

            foreach (var line in orderLines)
            {
                line.OrderId = order.Id;
                await repositories.orderProductSizeRepository.AddAsync(line, createdBy);
            }

            foreach (var payment in selectedPayments)
            {
                var isSimulatedBankPayment = payment.Option.Kind == "bank";
                var isDeliveryPayment = payment.Option.Kind == "delivery";
                var description = isSimulatedBankPayment
                    ? $"دفع بنكي محاكى تجريبيًا - {payment.Option.Name}"
                    : isDeliveryPayment
                        ? "مستحق عند التوصيل - لم يُحصّل بعد"
                        : $"دفع عبر نقطة البيع - {payment.Option.Name}";

                await repositories.orderPayViaRepository.AddAsync(new OrderPayVia
                {
                    OrderId = order.Id,
                    PosId = payment.Option.PosId,
                    BankId = payment.Option.BankId,
                    PaymentMethodId = payment.Option.PaymentMethodId,
                    PaymentType = isSimulatedBankPayment ? "simulated-bank" : payment.Option.Kind,
                    IsPaymentSimulated = isSimulatedBankPayment,
                    GatewayReference = isSimulatedBankPayment ? simulationReference : null,
                    Amount = payment.Request.Amount,
                    PaymentDate = isDeliveryPayment ? null : now,
                    Description = description
                }, createdBy);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }

        return Created(new List<SimulatedMenuOrderPaymentResponse>
        {
            new()
            {
                OrderId = order.Id,
                TotalAmount = totalAmount,
                PaidAmount = paidAmount,
                DueAmount = dueAmount,
                PaymentStatus = paymentStatus,
                IsPaymentSimulated = hasSimulatedBankPayment,
                SimulationReference = simulationReference
            }
        });
    }
}
