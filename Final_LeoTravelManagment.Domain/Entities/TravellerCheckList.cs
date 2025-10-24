using Final_LeoTravelManagment.Domain.Events;
using Final_LeoTravelManagment.Domain.Exceptions;
using Final_LeoTravelManagment.Domain.ValueObjects;
using Final_LeoTravelManagment.Shared.Abstractions.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Domain.Entities 
{
    public class TravellerCheckList : AggregateRoot<TravelerCheckListId>
    {
        //public Guid Id { get; set; }

        //public string Name { get;private set; }    

        //public string Destination { get;private set; } 


        public TravelerCheckListId Id { get; private set; }

        private TravelerCheckListName _name;

        private Destination _destination;


        private readonly LinkedList<TravelerItem> _items = new();


        internal TravellerCheckList(TravelerCheckListId id, TravelerCheckListName name, Destination destination)
        {
            Id = id;
            _name = name;
            _destination = destination;
        }




        private TravellerCheckList(TravelerCheckListId id, TravelerCheckListName name, Destination destination, LinkedList<TravelerItem> items)
            : this(id, name, destination)
        {
            _items = items;
        }


        public TravellerCheckList()
        {
            
        }

        public void AddItem(TravelerItem item)
        {
            var alreadyExists = _items.Any(x => x.Name == item.Name);

            if (alreadyExists)
            {
                throw new TravelerItemAlreadyExistException(_name,item.Name);
            }

            _items.AddLast(item);
            AddEvent(new TravelerItemAdded(this, item));
        }

        public void AddItems(IEnumerable<TravelerItem> items)
        {
            foreach(var item in items)
            {
                AddItem(item);   
            }
        }


        public void  TakeItem(string itemName)
        {
            var item = GetItem(itemName);
            var TravelerItem = item with { IsTaken = true };

            _items.Find(item).Value = TravelerItem;
            AddEvent(new TravelerItemTaken(this, item));
        }

        private TravelerItem GetItem(string itemName)
        {
            var item = _items.SingleOrDefault(x => x.Name == itemName);
            if (item is null)
            {
                throw new TravelerItemNotFoundException( itemName);
            }
            return item;
        }

        public void RemoveItem(string itemName)
        {
            var item = GetItem(itemName);
            _items.Remove(item);
            AddEvent(new TravelerItemRemoved(this, item));  
        }
    


    }
}
