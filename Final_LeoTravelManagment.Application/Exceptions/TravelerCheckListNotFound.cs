using Final_LeoTravelManagment.Domain.Exceptions;
using Final_LeoTravelManagment.Shared.Abstractions.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Application.Exceptions
{
    public class TravelerCheckListNotFound : TravelerCheckListException
    {
        public Guid Id { get; }

        public TravelerCheckListNotFound(Guid id) : base($"Travelr CheckList List with Id  '{id}'")
            => Id = id; 
    }
}
