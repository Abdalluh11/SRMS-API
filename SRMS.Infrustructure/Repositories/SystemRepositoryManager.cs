using SRMS.Infructructure.Abstracts;
using SRMS.Infrustructure.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Infrustructure.Repositories
{
    public class SystemRepositoryManager(
         IAdminRepository adminRepository,
         ICashierRepository cashierRepository,
         IDeliveryPersonRepository deliveryPersonRepository,
         IInventoryManagerRepository inventoryManagerRepository,
         IOtherEmployeeRepository otherEmployeeRepository,
         IPartyRepository partyRepository,
         IProductionManagerRepository productionManagerRepository,
         IAccountRepository accountRepository,
         IAttendanceRepository attendanceRepository,
         IBankRepository bankRepository,
         IBonusEmployeeRepository bonusEmployeeRepository,
         IConsumRepository consumRepository,
         ICookingPatchRepository cookingPatchRepository,
         ICostRepository costRepository,
         ICustomerRepository customerRepository,
         IDataRestaurantRepository dataRestaurantRepository,
         IDeductionRepository deductionRepository,
         IDepartmentEmployeeRepository departmentEmployeeRepository,
         IDetailsJournalRepository detailsJournalRepository,
         IEmployeeMealRepository employeeMealRepository,
         IEmployeeRepository employeeRepository,
         IEmployeeShiftRepository employeeShiftRepository,
         IFeedbackRepository feedbackRepository,
         IFeedbackSourceRepository feedbackSourceRepository,
         IGroupRepository groupRepository,
         IIngredientRepository ingredientRepository,
         IInventoryRepository inventoryRepository,
         IJournalEntryRepository journalEntryRepository,
         IKitchenRepository kitchenRepository,
         IKitchenDepartmentRepository kitchenDepartmentRepository,
         ILoanRepository loanRepository,
         ILocationOrderRepository locationOrderRepository,
         IMainInventoryRepository mainInventoryRepository,
         IMovementRepository movementRepository,
         INotificationRepository notificationRepository,
         IOfferProductSizeRepository offerProductSizeRepository,
         IOfferRepository offerRepository,
         IOrderMenuRepository orderMenuRepository,
         IOrderPayViaRepository orderPayViaRepository,
         IOrderProductSizeRepository orderProductSizeRepository,
         IPagePermissionRepository pagePermissionRepository,
         IPageRepository pageRepository,
         IPartiesAddressRepository partiesAddressRepository,
         IPartiesPhoneRepository partiesPhoneRepository,
         IPaymentMethodRepository paymentMethodRepository,
         IPosCashierRepository posCashierRepository,
         IPosSaleRepository posSaleRepository,
         IProductRepository productRepository,
         IProductSizeRepository productSizeRepository,
         IPurchaseInvoiceRepository purchaseInvoiceRepository,
         IPurchaseRepository purchaseRepository,
         IRefreshTokenRepository refreshTokenRepository,
         IRFIDTagRepository rFIDTagRepository,
         IRoleCreatGroupPageRepository roleCreatGroupPageRepository,
         IRolePermissionRepository rolePermissionRepository,
         ISalaryDueRepository salaryDueRepository,
         ISessionRepository sessionRepository,
         IShiftRepository shiftRepository,
         ISubInventoryRepository subInventoryRepository,
         ISupplierRepository supplierRepository,
         ISystemSettingRepository systemSettingRepository,
         IUnitOfMeasureRepository unitOfMeasureRepository,
    IUserPartyDetailsRepository userPartyDetailsRepository
         //IUserViewRepository userViewRepository

        ) : ISystemRepositoryManager
    {

        private readonly IUserPartyDetailsRepository userPartyDetailsRepository1 = userPartyDetailsRepository;
        private readonly IAdminRepository adminRepository1 = adminRepository;
        private readonly ICashierRepository cashierRepository1 = cashierRepository;
        private readonly IDeliveryPersonRepository deliveryPersonRepository1 = deliveryPersonRepository;
        private readonly IInventoryManagerRepository inventoryManagerRepository1 = inventoryManagerRepository;
        private readonly IOtherEmployeeRepository otherEmployeeRepository1 = otherEmployeeRepository;
        private readonly IPartyRepository partyRepository1 = partyRepository;
        private readonly IProductionManagerRepository productionManagerRepository1 = productionManagerRepository;
        private readonly IAccountRepository accountRepository1 = accountRepository;
        private readonly IAttendanceRepository attendanceRepository1 = attendanceRepository;
        private readonly IBankRepository bankRepository1 = bankRepository;
        private readonly IBonusEmployeeRepository bonusEmployeeRepository1 = bonusEmployeeRepository;
        private readonly IConsumRepository consumRepository1 = consumRepository;
        private readonly ICookingPatchRepository cookingPatchRepository1 = cookingPatchRepository;
        private readonly ICostRepository costRepository1 = costRepository;
        private readonly ICustomerRepository customerRepository1 = customerRepository;
        private readonly IDataRestaurantRepository dataRestaurantRepository1 = dataRestaurantRepository;
        private readonly IDeductionRepository deductionRepository1 = deductionRepository;
        private readonly IDepartmentEmployeeRepository departmentEmployeeRepository1 = departmentEmployeeRepository;
        private readonly IDetailsJournalRepository detailsJournalRepository1 = detailsJournalRepository;
        private readonly IEmployeeMealRepository employeeMealRepository1 = employeeMealRepository;
        private readonly IEmployeeRepository employeeRepository1 = employeeRepository;
        private readonly IEmployeeShiftRepository employeeShiftRepository1 = employeeShiftRepository;
        private readonly IFeedbackRepository feedbackRepository1 = feedbackRepository;
        private readonly IFeedbackSourceRepository feedbackSourceRepository1 = feedbackSourceRepository;
        private readonly IGroupRepository groupRepository1 = groupRepository;
        private readonly IIngredientRepository ingredientRepository1 = ingredientRepository;
        private readonly IInventoryRepository inventoryRepository1 = inventoryRepository;
        private readonly IJournalEntryRepository journalEntryRepository1 = journalEntryRepository;
        private readonly IKitchenRepository kitchenRepository1 = kitchenRepository;
        private readonly IKitchenDepartmentRepository kitchenDepartmentRepository1 = kitchenDepartmentRepository;
        private readonly ILoanRepository loanRepository1 = loanRepository;
        private readonly ILocationOrderRepository locationOrderRepository1 = locationOrderRepository;
        private readonly IMainInventoryRepository mainInventoryRepository1 = mainInventoryRepository;
        private readonly IMovementRepository movementRepository1 = movementRepository;
        private readonly INotificationRepository notificationRepository1 = notificationRepository;
        private readonly IOfferProductSizeRepository offerProductSizeRepository1 = offerProductSizeRepository;
        private readonly IOfferRepository offerRepository1 = offerRepository;
        private readonly IOrderMenuRepository orderMenuRepository1 = orderMenuRepository;
        private readonly IOrderPayViaRepository orderPayViaRepository1 = orderPayViaRepository;
        private readonly IOrderProductSizeRepository orderProductSizeRepository1 = orderProductSizeRepository;
        private readonly IPagePermissionRepository pagePermissionRepository1 = pagePermissionRepository;
        private readonly IPageRepository pageRepository1 = pageRepository;
        private readonly IPartiesAddressRepository partiesAddressRepository1 = partiesAddressRepository;
        private readonly IPartiesPhoneRepository partiesPhoneRepository1 = partiesPhoneRepository;
        private readonly IPaymentMethodRepository paymentMethodRepository1 = paymentMethodRepository;
        private readonly IPosCashierRepository posCashierRepository1 = posCashierRepository;
        private readonly IPosSaleRepository posSaleRepository1 = posSaleRepository;
        private readonly IProductRepository productRepository1 = productRepository;
        private readonly IProductSizeRepository productSizeRepository1 = productSizeRepository;
        private readonly IPurchaseInvoiceRepository purchaseInvoiceRepository1 = purchaseInvoiceRepository;
        private readonly IPurchaseRepository purchaseRepository1 = purchaseRepository;
        private readonly IRefreshTokenRepository refreshTokenRepository1 = refreshTokenRepository;
        private readonly IRFIDTagRepository rFIDTagRepository1 = rFIDTagRepository;
        private readonly IRoleCreatGroupPageRepository roleCreatGroupPageRepository1 = roleCreatGroupPageRepository;
        private readonly IRolePermissionRepository rolePermissionRepository1 = rolePermissionRepository;
        private readonly ISalaryDueRepository salaryDueRepository1 = salaryDueRepository;
        private readonly ISessionRepository sessionRepository1 = sessionRepository;
        private readonly IShiftRepository shiftRepository1 = shiftRepository;
        private readonly ISubInventoryRepository subInventoryRepository1 = subInventoryRepository;
        private readonly ISupplierRepository supplierRepository1 = supplierRepository;
        private readonly ISystemSettingRepository systemSettingRepository1 = systemSettingRepository;
        private readonly IUnitOfMeasureRepository unitOfMeasureRepository1 = unitOfMeasureRepository;
        //private readonly IUserViewRepository userViewRepository1 = userViewRepository;


        public IUserPartyDetailsRepository userPartyDetailsRepository => userPartyDetailsRepository1;
        public IAdminRepository adminRepository => adminRepository1;

        public ICashierRepository cashierRepository => cashierRepository1;

        public IDeliveryPersonRepository deliveryPersonRepository => deliveryPersonRepository1;

        public IInventoryManagerRepository inventoryManagerRepository => inventoryManagerRepository1;

        public IOtherEmployeeRepository otherEmployeeRepository => otherEmployeeRepository1;

        public IPartyRepository partyRepository => partyRepository1;

        public IProductionManagerRepository productionManagerRepository => productionManagerRepository1;

        public IAccountRepository accountRepository => accountRepository1;

        public IAttendanceRepository attendanceRepository => attendanceRepository1;

        public IBankRepository bankRepository => bankRepository1;

        public IBonusEmployeeRepository bonusEmployeeRepository => bonusEmployeeRepository1;

        public IConsumRepository consumRepository => consumRepository1;

        public ICookingPatchRepository cookingPatchRepository => cookingPatchRepository1;

        public ICostRepository costRepository => costRepository1;

        public ICustomerRepository customerRepository => customerRepository1;

        public IDataRestaurantRepository dataRestaurantRepository => dataRestaurantRepository1;
        public IDeductionRepository deductionRepository => deductionRepository1;

        public IDepartmentEmployeeRepository departmentEmployeeRepository => departmentEmployeeRepository1;

        public IDetailsJournalRepository detailsJournalRepository => detailsJournalRepository1;

        public IEmployeeMealRepository employeeMealRepository => employeeMealRepository1;

        public IEmployeeRepository employeeRepository => employeeRepository1;

        public IEmployeeShiftRepository employeeShiftRepository => employeeShiftRepository1;

        public IFeedbackRepository feedbackRepository => feedbackRepository1;

        public IFeedbackSourceRepository feedbackSourceRepository => feedbackSourceRepository1;

        public IGroupRepository groupRepository => groupRepository1;

        public IIngredientRepository ingredientRepository => ingredientRepository1;

        public IInventoryRepository inventoryRepository => inventoryRepository1;

        public IJournalEntryRepository journalEntryRepository => journalEntryRepository1;

        public IKitchenRepository kitchenRepository => kitchenRepository1;

        public IKitchenDepartmentRepository kitchenDepartmentRepository => kitchenDepartmentRepository1;

        public ILoanRepository loanRepository => loanRepository1;

        public ILocationOrderRepository locationOrderRepository => locationOrderRepository1;

        public IMainInventoryRepository mainInventoryRepository => mainInventoryRepository1;

        public IMovementRepository movementRepository => movementRepository1;

        public INotificationRepository notificationRepository => notificationRepository1;

        public IOfferProductSizeRepository offerProductSizeRepository => offerProductSizeRepository1;

        public IOfferRepository offerRepository => offerRepository1;
    
        public IOrderMenuRepository orderMenuRepository => orderMenuRepository1;

        public IOrderPayViaRepository orderPayViaRepository => orderPayViaRepository1;

        public IOrderProductSizeRepository orderProductSizeRepository => orderProductSizeRepository1;

        public IPagePermissionRepository pagePermissionRepository => pagePermissionRepository1;

        public IPageRepository pageRepository => pageRepository1;

        public IPartiesAddressRepository partiesAddressRepository => partiesAddressRepository1;

        public IPartiesPhoneRepository partiesPhoneRepository => partiesPhoneRepository1;

        public IPaymentMethodRepository paymentMethodRepository => paymentMethodRepository1;

        public IPosCashierRepository posCashierRepository => posCashierRepository1;

        public IPosSaleRepository posSaleRepository => posSaleRepository1;

        public IProductRepository productRepository => productRepository1;

        public IProductSizeRepository productSizeRepository => productSizeRepository1;

        public IPurchaseInvoiceRepository purchaseInvoiceRepository => purchaseInvoiceRepository1;
       
        public IPurchaseRepository purchaseRepository => purchaseRepository1;

        public IRefreshTokenRepository refreshTokenRepository => refreshTokenRepository1;

        public IRFIDTagRepository rFIDTagRepository => rFIDTagRepository1;

        public IRoleCreatGroupPageRepository roleCreatGroupPageRepository => roleCreatGroupPageRepository1;

        public IRolePermissionRepository rolePermissionRepository => rolePermissionRepository1;

        public ISalaryDueRepository salaryDueRepository => salaryDueRepository1;

        public ISessionRepository sessionRepository => sessionRepository1;
       
        public IShiftRepository shiftRepository => shiftRepository1;

        public ISubInventoryRepository subInventoryRepository => subInventoryRepository1;

        public ISupplierRepository supplierRepository => supplierRepository1;

        public IUnitOfMeasureRepository unitOfMeasureRepository => unitOfMeasureRepository1;

        //public IUserViewRepository userViewRepository => userViewRepository1;

        public ISystemSettingRepository systemSettingRepository => systemSettingRepository1;
    }
}
