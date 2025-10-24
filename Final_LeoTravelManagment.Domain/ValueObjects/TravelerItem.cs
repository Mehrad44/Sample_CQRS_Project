using Final_LeoTravelManagment.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Domain.ValueObjects
{
    public record TravelerItem
    {
        public string Name { get; }

        public uint Quantity { get; }   

        public bool IsTaken { get; init; }

        public TravelerItem(string name , uint quantity , bool isTaken = false)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new TravelerItemException();
            }
            
            Name = name;
            Quantity = quantity;    
            IsTaken = isTaken;  
        }
    }
}
