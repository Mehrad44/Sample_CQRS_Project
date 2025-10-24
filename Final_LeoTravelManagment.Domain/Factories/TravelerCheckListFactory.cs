using Final_LeoTravelManagment.Domain.Consts;
using Final_LeoTravelManagment.Domain.Entities;
using Final_LeoTravelManagment.Domain.Policies;
using Final_LeoTravelManagment.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Domain.Factories
{
    public sealed class TravelerCheckListFactory : ITravelCheckListFactory
    {
        private readonly IEnumerable<ITravelerItemsPolicy> _policies;


        public TravelerCheckListFactory(IEnumerable<ITravelerItemsPolicy> poilices)
            => _policies = poilices;


        public TravellerCheckList Create(TravelerCheckListId id, TravelerCheckListName name, Destination destination)
            => new(id , name, destination);


        public TravellerCheckList CreateWithDefualtItems(TravelerCheckListId id,TravelerCheckListName name,TravelDays days , Gender gender, Temperature temperature , Destination destination)
        {
            var data = new PolicyData(days , gender, temperature, destination);
            var applicablePolicies = _policies.Where(p => p.IsApplicable(data));

            var items = applicablePolicies.SelectMany(p => p.GenerateItems(data));
            var travelerCheckingList = Create(id, name, destination);

            travelerCheckingList.AddItems(items);

            return travelerCheckingList;


        }
    }
}
