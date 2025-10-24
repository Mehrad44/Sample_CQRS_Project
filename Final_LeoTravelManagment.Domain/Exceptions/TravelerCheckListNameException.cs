using Final_LeoTravelManagment.Shared.Abstractions.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Domain.Exceptions
{
    public class TravelerCheckListNameException : TravelerCheckListException
    {
        public TravelerCheckListNameException() : base("Traveler CheckList Name Can not be empty.")
        {
            
        }
    }
}
