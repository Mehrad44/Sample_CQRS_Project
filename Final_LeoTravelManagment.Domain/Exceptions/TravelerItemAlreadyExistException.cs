using Final_LeoTravelManagment.Shared.Abstractions.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Domain.Exceptions
{
    public class TravelerItemAlreadyExistException : TravelerCheckListException
    {
        public string ListName { get; }

        public string ItemName { get; }

        public TravelerItemAlreadyExistException(string listName , string itemName) 
            :base($"Traveler Check list {listName} alread defind item {itemName}")
        {
            ListName = listName;

            ItemName = itemName;    

        }
    }
}
