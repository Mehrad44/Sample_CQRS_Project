using Final_LeoTravelManagment.Domain.Entities;
using Final_LeoTravelManagment.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Domain.Repositories
{
    public interface ITravelerCheckListRepository
    {
        Task<TravellerCheckList> GetAsync(TravelerCheckListId id);

        Task AddAsync(TravellerCheckList travelerCheckList);

        Task UpdateAsync(TravellerCheckList travellerCheckList);

        Task DeleteAsync(TravellerCheckList travellerCheckList);
    }
}
