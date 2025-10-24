using Final_LeoTravelManagment.Domain.Entities;
using Final_LeoTravelManagment.Domain.Repositories;
using Final_LeoTravelManagment.Domain.ValueObjects;
using Final_LeoTravelManagment.Infrastructre.EF.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Infrastructre.EF.Repositories
{
    internal class TravelerCheckListRepository : ITravelerCheckListRepository
    {
        private readonly DbSet<TravellerCheckList> _travelerCheckList;
        private readonly WriteDbContext _writeDbContext;

        public TravelerCheckListRepository(WriteDbContext writeDbContext)
        {
            _travelerCheckList = writeDbContext.TravelerCheckLists;
            _writeDbContext = writeDbContext;
        }

        public Task<TravellerCheckList> GetAsync(TravelerCheckListId id)
            => _travelerCheckList.Include("_items").SingleOrDefaultAsync(pl => pl.Id == id);

        public async Task AddAsync(TravellerCheckList travelerhCkeList)
        {
            await _travelerCheckList.AddAsync(travelerhCkeList);

            await _writeDbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(TravellerCheckList travelerhCkeList)
        {
            _travelerCheckList.Update(travelerhCkeList);
            await _writeDbContext.SaveChangesAsync();
        }   

        public async Task DeleteAsync(TravellerCheckList travelerhCkeList)
        {
            _travelerCheckList.Remove(travelerhCkeList);
            await _writeDbContext.SaveChangesAsync();
        }   
    }
}
