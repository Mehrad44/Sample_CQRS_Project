using Final_LeoTravelManagment.Shared.Abstractions.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Application.Exceptions
{
    public class TravelerCheckListAlreadExistsException : TravelerCheckListException
    {

        public string Name { get; }
        public TravelerCheckListAlreadExistsException(string name) : base($"Traveler Check list with Name {name} already exits")
        {
            Name = name; 
        }
    }
}
