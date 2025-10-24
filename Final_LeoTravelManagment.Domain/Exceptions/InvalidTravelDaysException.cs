using Final_LeoTravelManagment.Shared.Abstractions.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Domain.Exceptions
{
    public class InvalidTravelDaysException : TravelerCheckListException
    {
        public ushort Value { get; }
        public InvalidTravelDaysException(ushort value) : base($"Value {value} is invalid")
            => Value = value;   
    }
}
