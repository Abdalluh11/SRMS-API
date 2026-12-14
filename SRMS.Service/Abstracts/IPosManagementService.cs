using SRMS.Data.Entities;

namespace SRMS.Service.Abstracts;

public interface IPosManagementService
{
    Task<PosManagementData> GetDataAsync(CancellationToken cancellationToken);
    Task<PosSale> CreatePosAsync(PosSaleCreateInput input, CancellationToken cancellationToken);
    Task<PosSale?> UpdatePosAsync(int id, PosSaleInput input, CancellationToken cancellationToken);
    Task<bool> DeletePosAsync(int id, CancellationToken cancellationToken);
    Task<PosCashier> CreateAssignmentAsync(PosCashierInput input, CancellationToken cancellationToken);
    Task<PosCashier?> UpdateAssignmentAsync(int id, PosCashierInput input, CancellationToken cancellationToken);
    Task<bool> DeleteAssignmentAsync(int id, CancellationToken cancellationToken);
    Task<OrderPayVia> CreatePaymentAsync(OrderPaymentInput input, CancellationToken cancellationToken);
    Task<OrderPayVia?> UpdatePaymentAsync(int id, OrderPaymentInput input, CancellationToken cancellationToken);
    Task<bool> DeletePaymentAsync(int id, CancellationToken cancellationToken);
}

public sealed record PosManagementData(
    IReadOnlyList<PosSaleChoice> PosSales,
    IReadOnlyList<PosCashierChoice> Assignments,
    IReadOnlyList<OrderPaymentChoice> Payments,
    IReadOnlyList<PaymentMethodOption> PaymentMethods,
    IReadOnlyList<AccountOption> Accounts,
    IReadOnlyList<CashierOption> Cashiers,
    IReadOnlyList<OrderChoice> Orders);

public sealed record PosSaleInput(int PaymentMethodId, int AccountId, string Description, string Type);
public sealed record PosSaleCreateInput(string Description, string Type);
public sealed record PosCashierInput(int CashierId, int PosId, DateTime? StartDate, DateTime? EndDate);
public sealed record OrderPaymentInput(int OrderId, int PosId, DateTime? PaymentDate, string Description, decimal Amount);
public sealed record OrderChoice(int Id, DateTime? OrderDate, decimal? NetAmount);
public sealed record PosSaleChoice(int Id, int PaymentMethodId, int AccountId, string Description, string Type);
public sealed record PosCashierChoice(int Id, int CashierId, int PosId, DateTime? StartDate, DateTime? EndDate);
public sealed record OrderPaymentChoice(int Id, int OrderId, int PosId, DateTime? PaymentDate, string Description, decimal Amount);
public sealed record PaymentMethodOption(int Id, string Name);
public sealed record AccountOption(int Id, string Name);
public sealed record CashierOption(int Id, bool TakeAwayFlag, bool LocalFlag);
