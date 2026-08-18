using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.DependencyInjection;
using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.InfrustructureBases;
using SRMS.Infrustructure.Repositories;
using SRMS.Service.Abstracts;

//using SRMS.Service.Abstracts;
using SRMS.Service.AuthServices.Implementations;
using SRMS.Service.AuthServices.Interfaces;
using SRMS.Service.Implementations;
using SRMS.Service.Implementations.PartyConnectors;
using SRMS.Service.Implementations.UserChildrenConnectors;

//using SRMS.Service.AuthServices.Implementations;
//using SRMS.Service.AuthServices.Interfaces;
//using SRMS.Service.Implementations;

//using SRMS.Service.Implementations;

namespace SRMS.Service
{
    public static class ModuleServiceDependencies
    {
        public static IServiceCollection AddServiceDependencies(this IServiceCollection services)
        {
            services.AddTransient<ISystemServiceManager, SystemServiceManager>();
            services.AddTransient<IAuthenticationService, AuthenticationService>();
            services.AddTransient<IAccountService, AccountService>();
            services.AddTransient<IApplicationUserService, ApplicationUserService>();
            //services.AddTransient<IAuthorizationService, AuthorizationService>();
            ////services.AddTransient<IEmailsService, EmailsService>();
            //services.AddTransient<IOrderMenuService, OrderMenuService>();
            services.AddTransient<IRoleService, RoleService>();
            services.AddTransient<ICurrentUserService, CurrentUserService>();
            services.AddTransient<IUnitOfMeasureService, UnitOfMeasureService>();
            services.AddTransient<IPaymentMethodService, PaymentMethodService>();
            services.AddTransient<IDepartmentEmployeeService, DepartmentEmployeeService>();
            
            //services.AddTransient<IEmployeeService, EmployeeService>();
            services.AddTransient<IProductSizeService, ProductSizeService>();
            services.AddTransient<IProductService, ProductService>();
            //services.AddTransient<ISessionService, SessionService>();
            //services.AddTransient<IMainInventoryService, MainInventoryService>();
            //services.AddTransient<IPosSaleService, PosSaleService>();
            services.AddTransient<IKitchenDepartmentService, KitchenDepartmentService>();
            //services.AddTransient<IKitchenService, KitchenService>();
            //services.AddTransient<IPartyService, PartyService>();
            services.AddTransient<IBankService, BankService>();
            //services.AddTransient<IBonusEmployeeRepository, BonusEmployeeRepository>();
            services.AddTransient<IUserPartyDetailsService, UserPartyDetailsService>();


            #region   Connectors
            //services.AddTransient<IUserConnector, ApplicationUserService>();
            services.AddTransient<IUserConnector, KitchenConnector>();
            services.AddTransient<IUserConnector,KitchenDepartmentConnector>();
            services.AddTransient<IUserConnector, MainInventoryConnector>();
            services.AddTransient<IUserConnector, OtherUserConnector>();
            services.AddTransient<IUserConnector, PartyConnector>();

            services.AddTransient<IUserConnector, PosSaleConnector>();
            services.AddTransient<IUserConnector, SessionConnector>();
            services.AddTransient<IUserConnector, CustomerConnector>();
            services.AddTransient<IUserConnector, EmployeeConnector>();
            services.AddTransient<IUserConnector, OtherPartyConnector>();
            services.AddTransient<IUserConnector, SupplierConnector>();

            services.AddTransient<IUserConnector, AdminConnector>();
            services.AddTransient<IUserConnector, CashierConnector>();
            services.AddTransient<IUserConnector, DeliveryPersonConnector>();
            services.AddTransient<IUserConnector, InventoryManagerConnector>();
            services.AddTransient<IUserConnector, OtherEmployeeConnector>();
            services.AddTransient<IUserConnector, ProductionManagerConnector>();
            #endregion


            return services;
        }
    }
}
