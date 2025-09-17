using GeneralQuery.Application.Interface;
using GeneralQuery.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GeneralQuery.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<HttpClient>();
            services.AddScoped<IGeneralQueryAppService, GeneralQueryAppService>();
            return services;
        }
    }
}
