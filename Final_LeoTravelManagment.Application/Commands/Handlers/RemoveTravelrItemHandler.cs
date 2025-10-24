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
    internal sealed class RemoveTravelrItemHandler : ICommandHandler<RemoveTravelerItem>
    {
        private readonly ITravelerCheckListRepository _repsitory;

        public RemoveTravelrItemHandler(ITravelerCheckListRepository repitory)
            => _repsitory = repitory;   


        public async Task HandleAsync(RemoveTravelerItem command)
        {
            var travlerCheckingList = await _repsitory.GetAsync(command.TravelerCheckListId);   

            if(travlerCheckingList is null)
            {
                throw new TravelerCheckListNotFound(command.TravelerCheckListId);
            }

            travlerCheckingList.RemoveItem(command.Name);

            await _repsitory.UpdateAsync(travlerCheckingList);
        }

    }
}
