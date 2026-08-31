using Autofac;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.DependencyInjection;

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
   
    public class MainModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterAssemblyTypes(AppDomain.CurrentDomain.Load("SRMS.Service"))
                   .Where(t => t.Name.EndsWith("Service") || t.Name.EndsWith("Manager"))
                   .AsImplementedInterfaces()
                   .InstancePerLifetimeScope();
        }
    }
}
