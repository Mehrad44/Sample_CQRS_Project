using Final_LeoTravelManagment.Shared.Abstractions.Queries;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Shared.Queries
{
    public static class Extensions
    {
        public static IServiceCollection AddQueries(this IServiceCollection services)
        {
            var assmebly = Assembly.GetCallingAssembly();


            services.AddSingleton<IQueryDispatcher, inMemoryQUeryDispatcher>();
            services.Scan(s => s.FromAssemblies(assmebly)
            .AddClasses(c => c.AssignableTo(typeof(IQueryHandler<,>)))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

            return services;    
        }
    }
}
