using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SRMS.Core.Behavior;
using SRMS.Core.Mapping.ApplicationUserMapping;
using SRMS.Core.Mapping.CustomerMapping;
using SRMS.Core.Mapping.EmployeeMapping;
using SRMS.Core.Mapping.KitchenDepartmentMapping;
using SRMS.Core.Mapping.KitchenMapping;
using SRMS.Core.Mapping.MainInventoryMapping;
using SRMS.Core.Mapping.OrderMenuMapping;
using SRMS.Core.Mapping.PosSaleMapping;
using SRMS.Core.Mapping.ProductMapping;
using SRMS.Core.Mapping.ProductSizeMapping;
using SRMS.Core.Mapping.RolesMapping;
using SRMS.Core.Mapping.SessionMapping;
using SRMS.Core.Mapping.SupplierMapping;


//using SRMS.Core.Mapping.UnitOfMeasure;
using SRMS.Core.Mapping.UnitOfMeasureMapping;
using System.Reflection;


//using SRMS.Core.Mapping.Roles;

//using SRMS.Core.Mapping.Roles;

//using SRMS.Core.Mapping.Accounts;

namespace SRMS.Core
{
    public static class ModuleCoreDependencies
    {
        public static IServiceCollection AddCoreDependencies(this IServiceCollection services)
        {
            // Configure AutoMapper

            services.AddAutoMapper(cfg =>
                                        {
                                            cfg.AddProfile<RoleProfile>();
                                            cfg.AddProfile<UnitOfMeasureProfile>();
                                            cfg.AddProfile<ApplicationUserProfile>();
                                            cfg.AddProfile<OrderMenuProfile>();
                                            cfg.AddProfile<ProductProfile>();
                                            cfg.AddProfile<ProductSizeProfile>();
                                            cfg.AddProfile<CustomerProfile>();
                                            cfg.AddProfile<EmployeeProfile>();
                                            cfg.AddProfile<KitchenProfile>();
                                            cfg.AddProfile<KitchenDepartmentProfile>();
                                            cfg.AddProfile<MainInventoryProfile>();
                                            cfg.AddProfile<PosSaleProfile>();
                                            cfg.AddProfile<SessionProfile>();
                                            cfg.AddProfile<SupplierProfile>();
                                        },
            Assembly.GetExecutingAssembly());

            //services.AddAutoMapper(AppData.CurrentData.GetAssemblies());
            //services.AddAutoMapper(Assembly.GetExecutingAssembly() ,se);

            // Get Validators 

            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            // configration of Mediator
           
         

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
            return services;
        }
    }
}
