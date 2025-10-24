using Final_LeoTravelManagment.Application.Services;
using Final_LeoTravelManagment.Infrastructre.EF.Context;
using Final_LeoTravelManagment.Infrastructre.EF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Infrastructre.EF.Services
{
    internal sealed class TravelerCheckListReadService : ITravelerCheckListReadService
    {
        private readonly DbSet<TravelerCheckListReadModel> _travelerCheckList;


        public TravelerCheckListReadService(ReadDbContext context)
            => _travelerCheckList = context.TravelerCheckList;
        public Task<bool> ExistsByNameAsync(string name)
               => _travelerCheckList.AnyAsync(pl => pl.Name == name);
    }
}
