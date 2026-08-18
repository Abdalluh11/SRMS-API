using SRMS.Api.HelperController;

namespace SRMS.Api
{
    public static class ModuleApiDependences
    {

        public static IServiceCollection AddApiDependencies(this IServiceCollection services)
        {
            services.AddTransient<IImageClass, ImageClass>();


            return services;
        }
    }
}
