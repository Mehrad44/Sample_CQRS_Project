using Final_LeoTravelManagment.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Domain.Policies
{
    public record PolicyData(TravelDays Days , Consts.Gender Gender , ValueObjects.Temperature Temperature,Destination Destination);
    
}
