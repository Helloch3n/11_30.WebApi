using GeneralQuery.Domain;
using GeneralQuery.Domain.Repositories;
using GeneralQuery.Infrastructure.External.SOA;
using GeneralQuery.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace GeneralQuery.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {

            services.AddScoped<IGeneralQueryTypeRepository, GeneralQueryTypeRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IErpService, ErpService>();
            //services.AddSingleton<IRabbitMQPublisher, RabbitMQPublisher>();

            // 可继续注册其他仓储或服务
            return services;
        }
    }
}
