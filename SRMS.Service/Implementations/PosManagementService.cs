using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.InfrustructureBases;
using SRMS.Service.Abstracts;

namespace SRMS.Service.Implementations;

public sealed class PosManagementService : IPosManagementService
{
    private readonly IPosSaleRepository _posRepository;
    private readonly IPosCashierRepository _assignmentRepository;
    private readonly IOrderPayViaRepository _paymentRepository;
    private readonly IPaymentMethodRepository _paymentMethodRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ICashierRepository _cashierRepository;
    private readonly IGenericRepositoryAsync<OrderMenu> _orderRepository;
    private readonly ILogger<PosManagementService> _logger;

    public PosManagementService(
        IPosSaleRepository posRepository,
        IPosCashierRepository assignmentRepository,
        IOrderPayViaRepository paymentRepository,
        IPaymentMethodRepository paymentMethodRepository,
        IAccountRepository accountRepository,
        ICashierRepository cashierRepository,
        IGenericRepositoryAsync<OrderMenu> orderRepository,
        ILogger<PosManagementService> logger)
    {
        _posRepository = posRepository;
        _assignmentRepository = assignmentRepository;
        _paymentRepository = paymentRepository;
        _paymentMethodRepository = paymentMethodRepository;
        _accountRepository = accountRepository;
        _cashierRepository = cashierRepository;
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task<PosManagementData> GetDataAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var posSales = await LoadDataAsync(nameof(PosManagementData.PosSales), _posRepository.GetTableNoTracking()
                .Select(pos => new PosSaleChoice(
                    (int?)pos.Id ?? 0,
                    (int?)pos.PaymentMethodId ?? 0,
                    (int?)pos.AccountId ?? 0,
                    pos.Description,
                    pos.Type)), cancellationToken);
        var assignments = await LoadDataAsync(nameof(PosManagementData.Assignments), _assignmentRepository.GetTableNoTracking()
                .Select(assignment => new PosCashierChoice(
                    (int?)assignment.Id ?? 0,
                    (int?)assignment.CashierId ?? 0,
                    (int?)assignment.PosId ?? 0,
                    assignment.StartDate,
                    assignment.EndDate)), cancellationToken);
        var payments = await LoadDataAsync(nameof(PosManagementData.Payments), _paymentRepository.GetTableNoTracking()
                .Select(payment => new OrderPaymentChoice(
                    (int?)payment.Id ?? 0,
                    (int?)payment.OrderId ?? 0,
                    (int?)payment.PosId ?? 0,
                    payment.PaymentDate,
                    payment.Description,
                    payment.Amount)), cancellationToken);
        var paymentMethods = await LoadDataAsync(nameof(PosManagementData.PaymentMethods), _paymentMethodRepository.GetTableNoTracking()
                .Select(method => new PaymentMethodOption((int?)method.Id ?? 0, method.Name)), cancellationToken);
        var accounts = await LoadDataAsync(nameof(PosManagementData.Accounts), _accountRepository.GetTableNoTracking()
                .Select(account => new AccountOption((int?)account.Id ?? 0, account.Name)), cancellationToken);
        var cashiers = await LoadDataAsync(nameof(PosManagementData.Cashiers), _cashierRepository.GetTableNoTracking()
                .Select(cashier => new CashierOption(
                    (int?)cashier.Id ?? 0,
                    (bool?)cashier.TakeAwayFlag ?? false,
                    (bool?)cashier.LocalFlag ?? false)), cancellationToken);
        var orders = await LoadDataAsync(nameof(PosManagementData.Orders), _orderRepository.GetTableNoTracking()
                .Select(order => new OrderChoice((int?)order.Id ?? 0, order.OrderDate, order.NetAmount)), cancellationToken);

        return new PosManagementData(posSales, assignments, payments, paymentMethods, accounts, cashiers, orders);
    }

    private async Task<List<T>> LoadDataAsync<T>(string dataSetName, IQueryable<T> query, CancellationToken cancellationToken)
    {
        try
        {
            return await query.ToListAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to load POS management data set {DataSetName}", dataSetName);
            throw;
        }
    }

    public async Task<PosSale> CreatePosAsync(PosSaleCreateInput input, CancellationToken cancellationToken)
    {
        ValidateNewPos(input);
        cancellationToken.ThrowIfCancellationRequested();

        using var transaction = _posRepository.BeginTransaction();
        try
        {
            var description = input.Description.Trim();
            var paymentMethod = await _paymentMethodRepository.AddAsync(new PaymentMethod
            {
                Name = description,
                ImageUrl = string.Empty
            });
            var account = await _accountRepository.AddAsync(new Account
            {
                ParentAccountId = null,
                Balance = 0,
                Name = description,
                Type = "Sub"
            });
            var posSale = await _posRepository.AddAsync(new PosSale
            {
                PaymentMethodId = paymentMethod.Id,
                AccountId = account.Id,
                Description = description,
                Type = input.Type.Trim().ToLowerInvariant()
            });

            await transaction.CommitAsync(cancellationToken);
            return posSale;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task<PosSale?> UpdatePosAsync(int id, PosSaleInput input, CancellationToken cancellationToken)
    {
        ValidatePos(input);
        await EnsureReferences(input, cancellationToken);
        var entity = await _posRepository.GetByIdAsync(id);
        if (entity is null) return null;
        entity.PaymentMethodId = input.PaymentMethodId;
        entity.AccountId = input.AccountId;
        entity.Description = input.Description.Trim();
        entity.Type = input.Type.Trim();
        await _posRepository.UpdateAsync(entity);
        return entity;
    }

    public async Task<bool> DeletePosAsync(int id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var entity = await _posRepository.GetByIdAsync(id);
        if (entity is null) return false;
        if (await _assignmentRepository.GetTableNoTracking().AnyAsync(x => x.PosId == id, cancellationToken) ||
            await _paymentRepository.GetTableNoTracking().AnyAsync(x => x.PosId == id, cancellationToken))
            throw new InvalidOperationException("لا يمكن حذف نقطة البيع لوجود إسنادات كاشير أو مدفوعات مرتبطة بها.");
        await _posRepository.DeleteAsync(entity);
        return true;
    }

    public async Task<PosCashier> CreateAssignmentAsync(PosCashierInput input, CancellationToken cancellationToken)
    {
        await ValidateAssignment(input, cancellationToken);
        return await _assignmentRepository.AddAsync(new PosCashier
        {
            CashierId = input.CashierId, PosId = input.PosId,
            StartDate = input.StartDate, EndDate = input.EndDate
        });
    }

    public async Task<PosCashier?> UpdateAssignmentAsync(int id, PosCashierInput input, CancellationToken cancellationToken)
    {
        await ValidateAssignment(input, cancellationToken);
        var entity = await _assignmentRepository.GetByIdAsync(id);
        if (entity is null) return null;
        entity.CashierId = input.CashierId;
        entity.PosId = input.PosId;
        entity.StartDate = input.StartDate;
        entity.EndDate = input.EndDate;
        await _assignmentRepository.UpdateAsync(entity);
        return entity;
    }

    public async Task<bool> DeleteAssignmentAsync(int id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var entity = await _assignmentRepository.GetByIdAsync(id);
        if (entity is null) return false;
        await _assignmentRepository.DeleteAsync(entity);
        return true;
    }

    public async Task<OrderPayVia> CreatePaymentAsync(OrderPaymentInput input, CancellationToken cancellationToken)
    {
        await ValidatePayment(input, cancellationToken);
        return await _paymentRepository.AddAsync(new OrderPayVia
        {
            OrderId = input.OrderId, PosId = input.PosId, PaymentDate = input.PaymentDate ?? DateTime.UtcNow,
            Description = input.Description.Trim(), Amount = input.Amount
        });
    }

    public async Task<OrderPayVia?> UpdatePaymentAsync(int id, OrderPaymentInput input, CancellationToken cancellationToken)
    {
        await ValidatePayment(input, cancellationToken);
        var entity = await _paymentRepository.GetByIdAsync(id);
        if (entity is null) return null;
        entity.OrderId = input.OrderId;
        entity.PosId = input.PosId;
        entity.PaymentDate = input.PaymentDate ?? DateTime.UtcNow;
        entity.Description = input.Description.Trim();
        entity.Amount = input.Amount;
        await _paymentRepository.UpdateAsync(entity);
        return entity;
    }

    public async Task<bool> DeletePaymentAsync(int id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var entity = await _paymentRepository.GetByIdAsync(id);
        if (entity is null) return false;
        await _paymentRepository.DeleteAsync(entity);
        return true;
    }

    private async Task EnsureReferences(PosSaleInput input, CancellationToken ct)
    {
        if (await _paymentMethodRepository.GetByIdAsync(input.PaymentMethodId) is null ||
            await _accountRepository.GetByIdAsync(input.AccountId) is null)
            throw new InvalidOperationException("طريقة الدفع أو الحساب المحدد غير موجود.");
        ct.ThrowIfCancellationRequested();
    }

    private async Task ValidateAssignment(PosCashierInput input, CancellationToken ct)
    {
        if (input.CashierId <= 0 || input.PosId <= 0 ||
            (input.StartDate.HasValue && input.EndDate.HasValue && input.EndDate < input.StartDate))
            throw new ArgumentException("تحقق من الكاشير ونقطة البيع ونطاق التاريخ.");
        if (await _cashierRepository.GetByIdAsync(input.CashierId) is null ||
            await _posRepository.GetByIdAsync(input.PosId) is null)
            throw new InvalidOperationException("الكاشير أو نقطة البيع المحددة غير موجودة.");
        ct.ThrowIfCancellationRequested();
    }

    private async Task ValidatePayment(OrderPaymentInput input, CancellationToken ct)
    {
        if (input.OrderId <= 0 || input.PosId <= 0 || input.Amount <= 0 ||
            decimal.Truncate(input.Amount) != input.Amount || string.IsNullOrWhiteSpace(input.Description) ||
            input.Description.Trim().Length > 255)
            throw new ArgumentException("أدخل طلبًا ونقطة بيع ومبلغًا صحيحًا ووصفًا لا يتجاوز 255 حرفًا.");
        if (await _orderRepository.GetByIdAsync(input.OrderId) is null ||
            await _posRepository.GetByIdAsync(input.PosId) is null)
            throw new InvalidOperationException("الطلب أو نقطة البيع المحددة غير موجودة.");
        ct.ThrowIfCancellationRequested();
    }

    private static void ValidatePos(PosSaleInput input)
    {
        if (input.PaymentMethodId <= 0 || input.AccountId <= 0 ||
            string.IsNullOrWhiteSpace(input.Description) || input.Description.Trim().Length > 255 ||
            !IsPosType(input.Type))
            throw new ArgumentException("طريقة الدفع والحساب والوصف والنوع حقول مطلوبة، وبحد أقصى 255 حرفًا للوصف والنوع.");
    }

    private static void ValidateNewPos(PosSaleCreateInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Description) || input.Description.Trim().Length > 255 ||
            (!string.Equals(input.Type?.Trim(), "local", StringComparison.OrdinalIgnoreCase) &&
             !string.Equals(input.Type?.Trim(), "takeaway", StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("أدخل وصف نقطة البيع واختر نوعًا محليًا أو سفريًا.");
    }

    private static bool IsPosType(string? type) =>
        string.Equals(type?.Trim(), "local", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(type?.Trim(), "takeaway", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(type?.Trim(), "online", StringComparison.OrdinalIgnoreCase);
}
