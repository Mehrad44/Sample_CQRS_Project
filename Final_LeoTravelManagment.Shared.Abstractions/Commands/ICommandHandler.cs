using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Shared.Abstractions.Commands
{
    public interface ICommandHandler<in TCommand> where TCommand : class , Icommand
    {
        Task HandleAsync(TCommand command);
    }
}
