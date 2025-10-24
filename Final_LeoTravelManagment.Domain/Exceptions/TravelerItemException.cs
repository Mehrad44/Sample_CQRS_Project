using Final_LeoTravelManagment.Shared.Abstractions.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Domain.Exceptions
{
    public class TravelerItemException : TravelerCheckListException
    {
        public TravelerItemException() : base("Travler item name cannot be empty")
        {
            
        }
    }
}
