using Final_LeoTravelManagment.Domain.Entities;
using Final_LeoTravelManagment.Domain.ValueObjects;
using Final_LeoTravelManagment.Shared.Abstractions.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Domain.Events
{
    public record TravelerItemAdded(TravellerCheckList TravelerCheckList , TravelerItem TravelerItem) : IDomainEvent;
    
}
