using SRMS.Infructructure.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Infrustructure.Abstracts
{
    public interface ISystemRepositoryManager
    { 
        IAdminRepository adminRepository { get; }
        ICashierRepository cashierRepository { get; }
        IDeliveryPersonRepository deliveryPersonRepository { get; }
        IInventoryManagerRepository inventoryManagerRepository { get; }
        IOtherEmployeeRepository otherEmployeeRepository { get; }
        IPartyRepository partyRepository { get; }
        IProductionManagerRepository productionManagerRepository { get; }
        IAccountRepository accountRepository { get; }
        IAttendanceRepository attendanceRepository { get; }
        IBankRepository bankRepository { get; }
        IBonusEmployeeRepository bonusEmployeeRepository { get; }
        IConsumRepository consumRepository { get; }
        ICookingPatchRepository cookingPatchRepository { get; }
        ICostRepository costRepository { get; }
        ICustomerRepository customerRepository { get; }
        IDataRestaurantRepository dataRestaurantRepository { get; }
        IDeductionRepository deductionRepository { get; }
        IDepartmentEmployeeRepository departmentEmployeeRepository { get; }
        IDetailsJournalRepository detailsJournalRepository { get; }
        IEmployeeMealRepository employeeMealRepository { get; }
        IEmployeeRepository employeeRepository { get; }
        IEmployeeShiftRepository employeeShiftRepository { get; }
        IFeedbackRepository feedbackRepository { get; }
        IFeedbackSourceRepository feedbackSourceRepository { get; }
        IGroupRepository groupRepository { get; }
        IIngredientRepository ingredientRepository { get; }
        IInventoryRepository inventoryRepository { get; }
        IJournalEntryRepository journalEntryRepository { get; }
        IKitchenRepository kitchenRepository { get; }
        IKitchenDepartmentRepository kitchenDepartmentRepository { get; }
        ILoanRepository loanRepository { get; }
        ILocationOrderRepository locationOrderRepository { get; }
        IMainInventoryRepository mainInventoryRepository { get; }
        IMovementRepository movementRepository { get; }
        INotificationRepository notificationRepository { get; }
        IOfferProductSizeRepository offerProductSizeRepository { get; }
        IOfferRepository offerRepository { get; }
        IOrderMenuRepository orderMenuRepository { get; }
        IOrderPayViaRepository orderPayViaRepository { get; }
        IOrderProductSizeRepository orderProductSizeRepository { get; }
        IPagePermissionRepository pagePermissionRepository { get; }
        IPageRepository pageRepository { get; }
        IPartiesAddressRepository partiesAddressRepository { get; }
        IPartiesPhoneRepository partiesPhoneRepository { get; }
        IPaymentMethodRepository paymentMethodRepository { get; }
        IPosCashierRepository posCashierRepository { get; }
        IPosSaleRepository posSaleRepository { get; }
        IProductRepository productRepository { get; }
        IProductSizeRepository productSizeRepository { get; }
        IPurchaseInvoiceRepository purchaseInvoiceRepository { get; }
        IPurchaseRepository purchaseRepository { get; }
        IRefreshTokenRepository refreshTokenRepository { get; }
        IRFIDTagRepository rFIDTagRepository { get; }
        IRoleCreatGroupPageRepository roleCreatGroupPageRepository { get; }
        IRolePermissionRepository rolePermissionRepository { get; }
        ISalaryDueRepository salaryDueRepository { get; }
        ISessionRepository sessionRepository { get; }
        IShiftRepository shiftRepository { get; }
        ISubInventoryRepository subInventoryRepository { get; }
        ISupplierRepository supplierRepository { get; }
        ISystemSettingRepository systemSettingRepository { get; }
        IUnitOfMeasureRepository unitOfMeasureRepository { get; }
        IUserPartyDetailsRepository userPartyDetailsRepository { get; }
        //IUserViewRepository userViewRepository { get; }
    }
}
