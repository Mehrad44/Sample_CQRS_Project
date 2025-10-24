using Final_LeoTravelManagment.Shared.Abstractions.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Final_LeoTravelManagment.Application.Commands
{
    public record AddTravelerItem(Guid TravelerCheckListId , string Name , uint Quantity) : Icommand;
  
}
