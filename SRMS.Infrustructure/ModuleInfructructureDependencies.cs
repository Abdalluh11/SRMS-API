using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using SRMS.Infructructure.Abstracts;
using SRMS.Infructructure.Repositories;
using SRMS.Infrustructure.Abstracts;

//using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.InfrustructureBases;
using SRMS.Infrustructure.Repositories;

//using SRMS.Infrustructure.Repositories;

namespace SRMS.Infrustructure
{
    public static class ModuleInfrustructureDependencies
    {
        public static IServiceCollection AddInfrustructureDependencies(this IServiceCollection services)
        {
            services.AddTransient<ISystemRepositoryManager, SystemRepositoryManager>();

            services.AddTransient<IAccountRepository, AccountRepository>();
            services.AddTransient<IAdminRepository, AdminRepository>();
            services.AddTransient<IAttendanceRepository, AttendanceRepository>();

            services.AddTransient<IBankRepository, BankRepository>();
            services.AddTransient<IBonusEmployeeRepository, BonusEmployeeRepository>();
         

            services.AddTransient<ICashierRepository, CashierRepository>();
            services.AddTransient<IConsumRepository, ConsumRepository>();
            services.AddTransient<ICookingPatchRepository, CookingPatchRepository>();
            services.AddTransient<ICostRepository, CostRepository>();
            services.AddTransient<ICustomerRepository, CustomerRepository>();

            services.AddTransient<IDataRestaurantRepository, DataRestaurantRepository>();
            services.AddTransient<IDeductionRepository, DeductionRepository>();
            services.AddTransient<IDeliveryPersonRepository, DeliveryPersonRepository>();
            services.AddTransient<IDepartmentEmployeeRepository, DepartmentEmployeeRepository>();
            services.AddTransient<IDetailsJournalRepository,DetailsJournalRepository>();

            services.AddTransient<IEmployeeMealRepository, EmployeeMealRepository>();
            services.AddTransient<IEmployeeRepository, EmployeeRepository>();
            services.AddTransient<IEmployeeShiftRepository, EmployeeShiftRepository>();

            services.AddTransient<IFeedbackRepository, FeedbackRepository>();
            services.AddTransient<IFeedbackSourceRepository, FeedbackSourceRepository>();

            services.AddTransient<IGroupRepository, GroupRepository>();

            services.AddTransient<IIngredientRepository, IngredientRepository>();
            services.AddTransient<IInventoryRepository, InvenotryRepository>();
            services.AddTransient<IInventoryManagerRepository, InventoryManagerRepository>();
            
            services.AddTransient<IJournalEntryRepository, JournalEntryRepository>();

            services.AddTransient<IKitchenDepartmentRepository, KitchenDepartmentRepository>();
            services.AddTransient<IKitchenRepository, KitchenRepository>();

            services.AddTransient<ILoanRepository, LoanRepository>();
            services.AddTransient<ILocationOrderRepository, LocationOrderRepository>();

            services.AddTransient<IMainInventoryRepository, MainInventoryRepository>();
            services.AddTransient<IMovementRepository,MovementRepository>();

            services.AddTransient<INotificationRepository, NotificationRepository>();

            services.AddTransient<IOfferProductSizeRepository, OfferProductSizeRepository>();
            services.AddTransient<IOfferRepository, OfferRepository>();
            services.AddTransient<IOrderMenuRepository, OrderMenuRepository>();
            services.AddTransient<IOrderPayViaRepository, OrderPayViaRepository>();
            services.AddTransient<IOrderProductSizeRepository, OrderProductSizeRepository>();
            services.AddTransient<IOtherEmployeeRepository, OtherEmployeeRepository>();

            services.AddTransient<IPagePermissionRepository, PagePermissionRepository>();
            services.AddTransient<IPageRepository, PageRepository>();
            services.AddTransient<IPartiesAddressRepository, PartiesAddressRepository>();
            services.AddTransient<IPartiesPhoneRepository, PartiesPhoneRepository>();
            services.AddTransient<IPartyRepository, PartyRepository>();
            services.AddTransient<IPaymentMethodRepository, PaymentMethodRepository>();
            services.AddTransient<IPosCashierRepository, PosCashierRepository>();
            services.AddTransient<IPosSaleRepository, PosSaleRepository>();
            services.AddTransient<IProductionManagerRepository, ProductionManagerRepository>();
            services.AddTransient<IProductRepository, ProductRepository>();
            services.AddTransient<IProductSizeRepository, ProductSizeRepository>();
            services.AddTransient<IPurchaseInvoiceRepository, PurchaseInvoiceRepository>();
            services.AddTransient<IPurchaseRepository, PurchaseRepository>();

            services.AddTransient<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddTransient<IRFIDTagRepository, RFIDTagRepository>();
            services.AddTransient<IRoleCreatGroupPageRepository, RoleCreatGroupPageRepository>();
            services.AddTransient<IRolePermissionRepository, RolePermissionRepository>();
            
            services.AddTransient<ISalaryDueRepository, SalaryDueRepository>();
            services.AddTransient<ISessionRepository, SessionRepository>();
            services.AddTransient<IShiftRepository, ShiftRepository>();
            services.AddTransient<ISubInventoryRepository, SubInventoryRepository>();
            services.AddTransient<ISupplierRepository, SupplierRepository>();
            services.AddTransient<ISystemSettingRepository, SystemSettingRepository>();

            services.AddTransient<IUnitOfMeasureRepository, UnitOfMeasureRepository>();
            services.AddTransient<IUserPartyDetailsRepository, UserPartyDetailsRepository>();
            services.AddTransient<IUserViewRepository, UserViewRepository>();

            services.AddTransient(typeof(IGenericRepositoryAsync<>), typeof(GenericRepositoryAsync<>));
            services.AddTransient(typeof(IBaseEntityGenericRepositoryAsync<>), typeof(BaseEntityGenericRepositoryAsync<>));

            return services;
        }
    }
}
