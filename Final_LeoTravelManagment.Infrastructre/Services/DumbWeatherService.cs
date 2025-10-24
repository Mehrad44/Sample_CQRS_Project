using Final_LeoTravelManagment.Application.DTO.External;
using Final_LeoTravelManagment.Application.Services;
using Final_LeoTravelManagment.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Infrastructre.Services
{
    internal sealed class DumbWeatherService : IWeatherService
    {
        public Task<WeatherDto> GetWeatherAsync(Destination localization)
            => Task.FromResult(new WeatherDto(new Random().Next(5, 30)));
    }
}
