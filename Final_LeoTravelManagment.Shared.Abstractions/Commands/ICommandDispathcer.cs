using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Shared.Abstractions.Commands
{
    public interface ICommandDispathcer
    {
        Task DispatchAsync<TCommand>(TCommand command) where TCommand : class, Icommand;

    }
}
