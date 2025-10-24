using Final_LeoTravelManagment.Domain.Consts;
using Final_LeoTravelManagment.Shared.Abstractions.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Application.Commands
{
    public record CreateTravelerCheckListWithItems(Guid Id , string Name , ushort Days , Gender Gender , DestinationWriteModel Destination) : Icommand;
    
    public record DestinationWriteModel(string City , string Country);
}
