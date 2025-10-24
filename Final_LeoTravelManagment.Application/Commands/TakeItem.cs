using Final_LeoTravelManagment.Shared.Abstractions.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Application.Commands
{
    public record TakeItem(Guid TravelerCheckListId, string Name) : Icommand;
}
