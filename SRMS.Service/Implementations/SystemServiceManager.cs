using SRMS.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Implementations
{
        public class SystemServiceManager(
               //IAdminService adminService,
               //ICashierService cashierService,
               //IDeliveryPersonService deliveryPersonService,
               //IInventoryManagerService inventoryManagerService,
               //IOtherEmployeeService otherEmployeeService,
               //IPartyService partyService,
               //IProductionManagerService productionManagerService,
               //IAccountService accountService,
               //IAttendanceService attendanceService,
               //IBonusEmployeeService bonusEmployeeService,
               //IConsumService consumService,
               //ICookingPatchService cookingPatchService,
               //ICostService costService,
               //ICustomerService customerService,
               //IDataRestaurantService dataRestaurantService,
               //IDeductionService deductionService,

               //IDetailsJournalService detailsJournalService,
               //IEmployeeMealService employeeMealService,
               //IEmployeeService employeeService,
               //IEmployeeShiftService employeeShiftService,
               //IFeedbackService feedbackService,
               //IFeedbackSourceService feedbackSourceService,
               //IGroupService groupService,
               //IIngredientService ingredientService,
               //IInventoryService inventoryService,
               //IJournalEntryService journalEntryService,
               //IKitchenService kitchenService,
               //IKitchenDepartmentService kitchenDepartmentService,
               //ILoanService loanService,
               //ILocationOrderService locationOrderService,
               //IMainInventoryService mainInventoryService,
               //IMovementService movementService,
               //INotificationService notificationService,
               //IOfferProductSizeService offerProductSizeService,
               //IOfferService offerService,
               //IOrderMenuService orderMenuService,
               //IOrderPayViaService orderPayViaService,
               //IOrderProductSizeService orderProductSizeService,
               //IPagePermissionService pagePermissionService,
               //IPageService pageService,
               //IPartiesAddressService partiesAddressService,
               //IPartiesPhoneService partiesPhoneService,

               //IPosCashierService posCashierService,
               //IPosSaleService posSaleService,
               //IProductService productService,
               //IProductSizeService productSizeService,
               //IPurchaseInvoiceService purchaseInvoiceService,
               //IPurchaseService purchaseService,
               //IRefreshTokenService refreshTokenService,
               //IRFIDTagService rFIDTagService,
               //IRoleCreatGroupPageService roleCreatGroupPageService,
               //IRolePermissionService rolePermissionService,
               //ISalaryDueService salaryDueService,
               //ISessionService sessionService,
               //IShiftService shiftService,
               //ISubInventoryService subInventoryService,
               //ISupplierService supplierService,
               //ISystemSettingService systemSettingService,

               //IUserViewService userViewService,
               //IPaymentMethodService paymentMethodService,
             IBankService bankService,
              IDepartmentEmployeeService departmentEmployeeService,
              IUnitOfMeasureService unitOfMeasureService,
              IUserPartyDetailsService userPartyDetailsService
            ) : ISystemServiceManager
        {
        //private readonly IAdminService adminService1 = adminService;
        //private readonly ICashierService cashierService1 = cashierService;
        //private readonly IDeliveryPersonService deliveryPersonService1 = deliveryPersonService;
        //private readonly IInventoryManagerService inventoryManagerService1 = inventoryManagerService;
        //private readonly IOtherEmployeeService otherEmployeeService1 = otherEmployeeService;
        //private readonly IPartyService partyService1 = partyService;
        //private readonly IProductionManagerService productionManagerService1 = productionManagerService;
        //private readonly IAccountService accountService1 = accountService;
        //private readonly IAttendanceService attendanceService1 = attendanceService;

        //private readonly IBonusEmployeeService bonusEmployeeService1 = bonusEmployeeService;
        //private readonly IConsumService consumService1 = consumService;
        //private readonly ICookingPatchService cookingPatchService1 = cookingPatchService;
        //private readonly ICostService costService1 = costService;
        //private readonly ICustomerService customerService1 = customerService;
        //private readonly IDataRestaurantService dataRestaurantService1 = dataRestaurantService;
        //private readonly IDeductionService deductionService1 = deductionService;

        //private readonly IDetailsJournalService detailsJournalService1 = detailsJournalService;
        //private readonly IEmployeeMealService employeeMealService1 = employeeMealService;
        //private readonly IEmployeeService employeeService1 = employeeService;
        //private readonly IEmployeeShiftService employeeShiftService1 = employeeShiftService;
        //private readonly IFeedbackService feedbackService1 = feedbackService;
        //private readonly IFeedbackSourceService feedbackSourceService1 = feedbackSourceService;
        //private readonly IGroupService groupService1 = groupService;
        //private readonly IIngredientService ingredientService1 = ingredientService;
        //private readonly IInventoryService inventoryService1 = inventoryService;
        //private readonly IJournalEntryService journalEntryService1 = journalEntryService;
        //private readonly IKitchenService kitchenService1 = kitchenService;
        //private readonly IKitchenDepartmentService kitchenDepartmentService1 = kitchenDepartmentService;
        //private readonly ILoanService loanService1 = loanService;
        //private readonly ILocationOrderService locationOrderService1 = locationOrderService;
        //private readonly IMainInventoryService mainInventoryService1 = mainInventoryService;
        //private readonly IMovementService movementService1 = movementService;
        //private readonly INotificationService notificationService1 = notificationService;
        //private readonly IOfferProductSizeService offerProductSizeService1 = offerProductSizeService;
        //private readonly IOfferService offerService1 = offerService;
        //private readonly IOrderMenuService orderMenuService1 = orderMenuService;
        //private readonly IOrderPayViaService orderPayViaService1 = orderPayViaService;
        //private readonly IOrderProductSizeService orderProductSizeService1 = orderProductSizeService;
        //private readonly IPagePermissionService pagePermissionService1 = pagePermissionService;
        //private readonly IPageService pageService1 = pageService;
        //private readonly IPartiesAddressService partiesAddressService1 = partiesAddressService;
        //private readonly IPartiesPhoneService partiesPhoneService1 = partiesPhoneService;
        //private readonly IPosCashierService posCashierService1 = posCashierService;
        //private readonly IPosSaleService posSaleService1 = posSaleService;
        //private readonly IProductService productService1 = productService;
        //private readonly IProductSizeService productSizeService1 = productSizeService;
        //private readonly IPurchaseInvoiceService purchaseInvoiceService1 = purchaseInvoiceService;
        //private readonly IPurchaseService purchaseService1 = purchaseService;
        //private readonly IRefreshTokenService refreshTokenService1 = refreshTokenService;
        //private readonly IRFIDTagService rFIDTagService1 = rFIDTagService;
        //private readonly IRoleCreatGroupPageService roleCreatGroupPageService1 = roleCreatGroupPageService;
        //private readonly IRolePermissionService rolePermissionService1 = rolePermissionService;
        //private readonly ISalaryDueService salaryDueService1 = salaryDueService;
        //private readonly ISessionService sessionService1 = sessionService;
        //private readonly IShiftService shiftService1 = shiftService;
        //private readonly ISubInventoryService subInventoryService1 = subInventoryService;
        //private readonly ISupplierService supplierService1 = supplierService;
        //private readonly ISystemSettingService systemSettingService1 = systemSettingService;
        //private readonly IUserViewService userViewService1 = userViewService;
        //private readonly IPaymentMethodService paymentMethodService1 = paymentMethodService;
        private readonly IUserPartyDetailsService userPartyDetailsService1 = userPartyDetailsService; 
        private readonly IBankService bankService1 = bankService;
        private readonly IUnitOfMeasureService unitOfMeasureService1 = unitOfMeasureService;
        private readonly IDepartmentEmployeeService departmentEmployeeService1 = departmentEmployeeService;



        public IBankService bankService => bankService1;
        public IUnitOfMeasureService unitOfMeasureService => unitOfMeasureService1;
        public IDepartmentEmployeeService departmentEmployeeService => departmentEmployeeService1;

        public IUserPartyDetailsService userPartyDetailsService => userPartyDetailsService1;
        //public IAdminService adminService => adminService1;
        //public ICashierService cashierService => cashierService1;
        //public IDeliveryPersonService deliveryPersonService => deliveryPersonService1;
        //public IInventoryManagerService inventoryManagerService => inventoryManagerService1;
        //public IOtherEmployeeService otherEmployeeService => otherEmployeeService1;
        //public IPartyService partyService => partyService1;
        //public IProductionManagerService productionManagerService => productionManagerService1;
        //public IAccountService accountService => accountService1;
        //public IAttendanceService attendanceService => attendanceService1;




        //public IBonusEmployeeService bonusEmployeeService => bonusEmployeeService1;

        //public IConsumService consumService => consumService1;

        //public ICookingPatchService cookingPatchService => cookingPatchService1;

        //public ICostService costService => costService1;

        //public ICustomerService customerService => customerService1;

        //public IDataRestaurantService dataRestaurantService => dataRestaurantService1;
        //public IDeductionService deductionService => deductionService1;



        //public IDetailsJournalService detailsJournalService => detailsJournalService1;

        //public IEmployeeMealService employeeMealService => employeeMealService1;

        //public IEmployeeService employeeService => employeeService1;

        //public IEmployeeShiftService employeeShiftService => employeeShiftService1;

        //public IFeedbackService feedbackService => feedbackService1;

        //public IFeedbackSourceService feedbackSourceService => feedbackSourceService1;

        //public IGroupService groupService => groupService1;

        //public IIngredientService ingredientService => ingredientService1;

        //public IInventoryService inventoryService => inventoryService1;

        //public IJournalEntryService journalEntryService => journalEntryService1;

        //public IKitchenService kitchenService => kitchenService1;

        //public IKitchenDepartmentService kitchenDepartmentService => kitchenDepartmentService1;

        //public ILoanService loanService => loanService1;

        //public ILocationOrderService locationOrderService => locationOrderService1;

        //public IMainInventoryService mainInventoryService => mainInventoryService1;

        //public IMovementService movementService => movementService1;

        //public INotificationService notificationService => notificationService1;

        //public IOfferProductSizeService offerProductSizeService => offerProductSizeService1;

        //public IOfferService offerService => offerService1;

        //public IOrderMenuService orderMenuService => orderMenuService1;

        //public IOrderPayViaService orderPayViaService => orderPayViaService1;

        //public IOrderProductSizeService orderProductSizeService => orderProductSizeService1;

        //public IPagePermissionService pagePermissionService => pagePermissionService1;

        //public IPageService pageService => pageService1;

        //public IPartiesAddressService partiesAddressService => partiesAddressService1;

        //public IPartiesPhoneService partiesPhoneService => partiesPhoneService1;

        //public IPaymentMethodService paymentMethodService => paymentMethodService1;

        //public IPosCashierService posCashierService => posCashierService1;

        //public IPosSaleService posSaleService => posSaleService1;

        //public IProductService productService => productService1;

        //public IProductSizeService productSizeService => productSizeService1;

        //public IPurchaseInvoiceService purchaseInvoiceService => purchaseInvoiceService1;

        //public IPurchaseService purchaseService => purchaseService1;

        //public IRefreshTokenService refreshTokenService => refreshTokenService1;

        //public IRFIDTagService rFIDTagService => rFIDTagService1;

        //public IRoleCreatGroupPageService roleCreatGroupPageService => roleCreatGroupPageService1;

        //public IRolePermissionService rolePermissionService => rolePermissionService1;

        //public ISalaryDueService salaryDueService => salaryDueService1;

        //public ISessionService sessionService => sessionService1;

        //public IShiftService shiftService => shiftService1;

        //public ISubInventoryService subInventoryService => subInventoryService1;

        //public ISupplierService supplierService => supplierService1;



        //public IUserViewService userViewService => userViewService1;

        //public ISystemSettingService systemSettingService => systemSettingService1;
    }
    }


