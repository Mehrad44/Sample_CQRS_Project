using Final_LeoTravelManagment.Application.Exceptions;
using Final_LeoTravelManagment.Domain.Repositories;
using Final_LeoTravelManagment.Shared.Abstractions.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Application.Commands.Handlers
{
    internal sealed class RemoveTravelerItemHandler : ICommandHandler<RemoveTravelerItem>
    {
        private readonly ITravelerCheckListRepository _repository;

        public RemoveTravelerItemHandler(ITravelerCheckListRepository repository)
            => _repository = repository;


        public async Task HandleAsync(RemoveTravelerItem command)
        {
            var travelerCheckingList = await _repository.GetAsync(command.TravelerCheckListId);

            if (travelerCheckingList == null)
            {
                throw new TravelerCheckListNotFound(command.TravelerCheckListId);
            }

            travelerCheckingList.RemoveItem(command.Name);

            await _repository.UpdateAsync(travelerCheckingList);
        }
    }
}
