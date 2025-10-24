using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Shared.Abstractions.Exceptions
{
    public abstract class TravelerCheckListException : Exception
    {
        protected TravelerCheckListException(string message) : base(message) 
        {

        }

    }
}
