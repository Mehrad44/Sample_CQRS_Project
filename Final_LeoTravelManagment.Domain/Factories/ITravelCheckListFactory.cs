using Final_LeoTravelManagment.Domain.Consts;
using Final_LeoTravelManagment.Domain.Entities;
using Final_LeoTravelManagment.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Domain.Factories
{
    public interface ITravelCheckListFactory
    {
        TravellerCheckList Create(TravelerCheckListId id, TravelerCheckListName name, Destination destination);

        TravellerCheckList CreateWithDefualtItems(TravelerCheckListId id, TravelerCheckListName name, TravelDays days, Gender gender, Temperature temperature, Destination destination);
    }
}
