using Final_LeoTravelManagment.Application.Services;
using Final_LeoTravelManagment.Domain.Repositories;
using Final_LeoTravelManagment.Infrastructre.EF.Context;
using Final_LeoTravelManagment.Infrastructre.EF.Options;
using Final_LeoTravelManagment.Infrastructre.EF.Repositories;
using Final_LeoTravelManagment.Infrastructre.EF.Services;
using Final_LeoTravelManagment.Shared.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Infrastructre.EF
{
    internal static class Extensions
    {
        public static IServiceCollection AddSQLDB(this IServiceCollection services , IConfiguration configuration)
        {
            services.AddScoped<ITravelerCheckListRepository, TravelerCheckListRepository>();

            services.AddScoped<ITravelerCheckListReadService, TravelerCheckListReadService>();


            var options = configuration.GetOptions<DataBaseOptions>("DatabaseConnectionString");
            services.AddDbContext<ReadDbContext>(ctx =>
            ctx.UseSqlServer(options.ConnectionString));    
            services.AddDbContext<WriteDbContext>(ctx =>
            ctx.UseSqlServer(options.ConnectionString));    

            return services;                    
        }
    }
}
