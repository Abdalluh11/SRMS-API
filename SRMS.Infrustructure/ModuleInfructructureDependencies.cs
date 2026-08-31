using Autofac;
using SRMS.Infrustructure.InfrustructureBases;
namespace SRMS.Infrustructure
{
    public class MainModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {

            builder.RegisterGeneric(typeof(GenericRepositoryAsync<>)).As(typeof(IGenericRepositoryAsync<>));
            builder.RegisterGeneric(typeof(BaseEntityGenericRepositoryAsync<>)).As(typeof(IBaseEntityGenericRepositoryAsync<>));

            builder.RegisterAssemblyTypes(AppDomain.CurrentDomain.Load("SRMS.Infrustructure"))
                   .Where(t => t.Name.EndsWith("Repository") || t.Name.EndsWith("Manager"))
                   .AsImplementedInterfaces()
                   .InstancePerLifetimeScope();
        }
    }
}
