using Final_LeoTravelManagment.Application.Exceptions;
using Final_LeoTravelManagment.Application.Services;
using Final_LeoTravelManagment.Domain.Factories;
using Final_LeoTravelManagment.Domain.Repositories;
using Final_LeoTravelManagment.Domain.ValueObjects;
using Final_LeoTravelManagment.Shared.Abstractions.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Application.Commands.Handlers
{
    public class CreateTravelerCheckListWithItemsHandler : ICommandHandler<CreateTravelerCheckListWithItems>
    {
        private readonly ITravelerCheckListRepository _respository;

        private readonly ITravelCheckListFactory _factory;

        private readonly IWeatherService _weatherService;

        private readonly ITravelerCheckListReadService _readService;


        public CreateTravelerCheckListWithItemsHandler(ITravelerCheckListRepository repository , ITravelCheckListFactory factory , 
            IWeatherService weatherService , ITravelerCheckListReadService readService)
        {
            _respository = repository;  
            _factory = factory;
            _weatherService = weatherService;   
            _readService = readService; 
        }



        public async Task HandleAsync(CreateTravelerCheckListWithItems command)
        {
            var (id, name , days , gender , DestiniationWriteModel) = command;

            if(await _readService.ExistsByNameAsync(name))
            {
                throw new TravelerCheckListAlreadExistsException(name); 
            }

            var destination = new Destination(DestiniationWriteModel.City, DestiniationWriteModel.Country);
            var weather = await _weatherService.GetWeatherAsync(destination);


            if(weather is null)
            {
                throw new MissingDestinationWeatherException(destination);
            }

            var TravelerCheckList = _factory.CreateWithDefualtItems(id, name, days, gender, weather.Temperature, destination);

            await _respository.AddAsync(TravelerCheckList); 
        }
    }
}
