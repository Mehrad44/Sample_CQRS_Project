using Final_LeoTravelManagment.Domain.ValueObjects;
using Final_LeoTravelManagment.Shared.Abstractions.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Application.Exceptions
{
    public class MissingDestinationWeatherException : TravelerCheckListException
    {
        public Destination Destination { get; }


        public MissingDestinationWeatherException(Destination destination)
            : base($"Could Fetch weather data for Destination '{destination.Country}/{destination.City}'")
        {
            Destination = destination;
        }

    }
}
