using Final_LeoTravelManagment.Application.Services;
using Final_LeoTravelManagment.Infrastructre.EF;
using Final_LeoTravelManagment.Infrastructre.Logging;
using Final_LeoTravelManagment.Infrastructre.Services;
using Final_LeoTravelManagment.Shared.Abstractions.Commands;
using Final_LeoTravelManagment.Shared.Queries;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Infrastructre
{
    public static class Extensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration )
        {
            services.AddSQLDB(configuration);
            services.AddQueries();
            services.AddSingleton<IWeatherService, DumbWeatherService>();

            services.TryDecorate(typeof(ICommandHandler<>), typeof(LoggingCommandHandlerDecorator<>));

            return services;
        }
    }

}
