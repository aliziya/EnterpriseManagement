using Contracts.CookingContracts;
using Core.CookingServices;
using Core.KitchenServices;
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseManagement.IOC
{
    public static class ConfigureServices
    {
        public static void AddServices(this IServiceCollection services)
        {
            services.AddSingleton<ICookingRobot, GrillRobot>();
            services.AddSingleton<ICookingRobot, OvenRobot>();
            services.AddSingleton<ICookingRobot, SteamerRobot>();
            services.AddSingleton<KitchenService>();
        }
    }
}
