using Final_LeoTravelManagment.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Domain.Policies.Temperature
{
    internal sealed class LowTemperatuerPolicy : ITravelerItemsPolicy
    {
        public bool IsApplicable(PolicyData data)
            => data.Temperature < 10D;


        public IEnumerable<TravelerItem> GenerateItems(PolicyData data)
            => new List<TravelerItem>
            {
                new("Winter hat",1),
                new("Scarf",1),
                new("Gloves",1),
                new("Hoddie",1),
                new("Warm jacket",1),
            };
    }
}
