using SRMS.Infructructure.Abstracts;
using SRMS.Infrustructure.Abstracts;
using SRMS.Service.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Abstracts
{
    public interface ISystemServiceManager
    {
        IBankService bankService { get; }
       IUnitOfMeasureService unitOfMeasureService { get; }
       IDepartmentEmployeeService departmentEmployeeService { get; }
        IUserPartyDetailsService userPartyDetailsService { get; }
        //IAdminService adminService { get; }
        //ICashierService cashierService { get; }
        //IDeliveryPersonService deliveryPersonService { get; }
        //IInventoryManagerService inventoryManagerService { get; }
        //IOtherEmployeeService otherEmployeeService { get; }
        //IPartyService partyService { get; }
        //IProductionManagerService productionManagerService { get; }
        //IAccountService accountService { get; }
        //IAttendanceService attendanceService { get; }
        //IBankService bankService { get; }
        //IBonusEmployeeService bonusEmployeeService { get; }
        //IConsumService consumService { get; }
        //ICookingPatchService cookingPatchService { get; }
        //ICostService costService { get; }
        //ICustomerService customerService { get; }
        //IDataRestaurantService dataRestaurantService { get; }
        //IDeductionService deductionService { get; }
        //IDepartmentEmployeeService departmentEmployeeService { get; }
        //IDetailsJournalService detailsJournalService { get; }
        //IEmployeeMealService employeeMealService { get; }
        //IEmployeeService employeeService { get; }
        //IEmployeeShiftService employeeShiftService { get; }
        //IFeedbackService feedbackService { get; }
        //IFeedbackSourceService feedbackSourceService { get; }
        //IGroupService groupService { get; }
        //IIngredientService ingredientService { get; }
        //IInventoryService inventoryService { get; }
        //IJournalEntryService journalEntryService { get; }
        //IKitchenService kitchenService { get; }
        //IKitchenDepartmentService kitchenDepartmentService { get; }
        //ILoanService loanService { get; }
        //ILocationOrderService locationOrderService { get; }
        //IMainInventoryService mainInventoryService { get; }
        //IMovementService movementService { get; }
        //INotificationService notificationService { get; }
        //IOfferProductSizeService offerProductSizeService { get; }
        //IOfferService offerService { get; }
        //IOrderMenuService orderMenuService { get; }
        //IOrderPayViaService orderPayViaService { get; }
        //IOrderProductSizeService orderProductSizeService { get; }
        //IPagePermissionService pagePermissionService { get; }
        //IPageService pageService { get; }
        //IPartiesAddressService partiesAddressService { get; }
        //IPartiesPhoneService partiesPhoneService { get; }
        //IPaymentMethodService paymentMethodService { get; }
        //IPosCashierService posCashierService { get; }
        //IPosSaleService posSaleService { get; }
        //IProductService productService { get; }
        //IProductSizeService productSizeService { get; }
        //IPurchaseInvoiceService purchaseInvoiceService { get; }
        //IPurchaseService purchaseService { get; }
        //IRefreshTokenService refreshTokenService { get; }
        //IRFIDTagService rFIDTagService { get; }
        //IRoleCreatGroupPageService roleCreatGroupPageService { get; }
        //IRolePermissionService rolePermissionService { get; }
        //ISalaryDueService salaryDueService { get; }
        //ISessionService sessionService { get; }
        //IShiftService shiftService { get; }
        //ISubInventoryService subInventoryService { get; }
        //ISupplierService supplierService { get; }
        //ISystemSettingService systemSettingService { get; }
        //IUnitOfMeasureService unitOfMeasureService { get; }
        //IUserViewService userViewService { get; }
    }
}
