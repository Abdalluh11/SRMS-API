using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SRMS.Core.Behavior;
//using SRMS.Core.Mapping.ApplicationUserMapping;
//using SRMS.Core.Mapping.CustomerMapping;
//using SRMS.Core.Mapping.EmployeeMapping;
//using SRMS.Core.Mapping.KitchenDepartmentMapping;
//using SRMS.Core.Mapping.KitchenMapping;
//using SRMS.Core.Mapping.MainInventoryMapping;
//using SRMS.Core.Mapping.OrderMenuMapping;
//using SRMS.Core.Mapping.PosSaleMapping;
//using SRMS.Core.Mapping.ProductMapping;
//using SRMS.Core.Mapping.ProductSizeMapping;
//using SRMS.Core.Mapping.RolesMapping;
//using SRMS.Core.Mapping.SessionMapping;
//using SRMS.Core.Mapping.SupplierMapping;


//using SRMS.Core.Mapping.UnitOfMeasure;
using SRMS.Core.Mapping.UnitOfMeasureMapping;
using SRMS.Data.Entities;
using System.Reflection;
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
            // AutoMapper
            services.AddAutoMapper(_ => { }, Assembly.GetExecutingAssembly());
            // FluentValidation
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            // MediatR Validation Pipeline
            services.AddTransient(
                typeof(IPipelineBehavior<,>),
                typeof(ValidationBehavior<,>));

            // MediatR
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssemblies(
                    Assembly.GetExecutingAssembly()));
            return services;
        }
    }
}
