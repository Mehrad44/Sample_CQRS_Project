using Final_LeoTravelManagment.Application.DTO;
using Final_LeoTravelManagment.Domain.ValueObjects;
using Final_LeoTravelManagment.Infrastructre.EF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Infrastructre.EF.Queries
{
    internal static class Extensions
    {
        public static TravelerCheckListDto AsDto(this TravelerCheckListReadModel readModel)
            => new()
            {
                Id = readModel.Id,
                Name = readModel.Name,
                Derstination = new DestinationDto
                {
                    City = readModel.Destination?.City,
                    Country = readModel.Destination?.Country
                },
                Items = readModel.Items?.Select(pi => new TravelerItemDto
                {
                    Name = pi.Name,
                    Qunatity = pi.Quantity,
                    IsTaken = pi.IsTaken,
                })
            };

    }
}
