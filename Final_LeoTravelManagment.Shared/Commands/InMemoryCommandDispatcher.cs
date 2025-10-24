using Final_LeoTravelManagment.Shared.Abstractions.Commands;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Shared.Commands
{
    internal sealed class InMemoryCommandDispatcher : ICommandDispathcer
    {
        private readonly IServiceProvider _serviceProvider;


        public InMemoryCommandDispatcher(IServiceProvider serviceProvider)
            => _serviceProvider = serviceProvider;



        public async Task DispatchAsync<TCommand>(TCommand command) where TCommand : class, Icommand
        {
            using var scope = _serviceProvider.CreateScope();
            var handler = scope.ServiceProvider.GetRequiredService<ICommandHandler<TCommand>>();

            await handler.HandleAsync(command); 
        }
    }
}
