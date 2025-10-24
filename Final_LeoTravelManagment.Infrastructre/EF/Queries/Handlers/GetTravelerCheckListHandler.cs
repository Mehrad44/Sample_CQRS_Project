
using Final_LeoTravelManagment.Application.DTO;
using Final_LeoTravelManagment.Domain.Repositories;
using Final_LeoTravelManagment.Infrastructre.EF.Context;
using Final_LeoTravelManagment.Infrastructre.EF.Models;
using Final_LeoTravelManagment.Infrastructre.EF.Queries;
using Final_LeoTravelManagment.Shared.Abstractions.Queries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Application.Queries.Handlers
{
    internal sealed class GetTravelerCheckListHandler : IQueryHandler<GetTravelerCheckList,TravelerCheckListDto>
    {
        private readonly DbSet<TravelerCheckListReadModel> _TravelerCheckList;

        public GetTravelerCheckListHandler(ReadDbContext context)
                => _TravelerCheckList = context.TravelerCheckList;


        public Task<TravelerCheckListDto> HandleAsync(GetTravelerCheckList query)
                => _TravelerCheckList
            .Include(pl => pl.Items)
            .Where(pl => pl.Id == query.Id)
            .Select(pl => pl.AsDto())
            .AsNoTracking()
            .SingleOrDefaultAsync();    
    }
}
