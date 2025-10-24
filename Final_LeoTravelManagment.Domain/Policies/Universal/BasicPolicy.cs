using Final_LeoTravelManagment.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Domain.Policies.Universal
{
    internal sealed class BasicPolicy : ITravelerItemsPolicy
    {
        private const uint MaximumQunatityOfClothes = 7;

        public bool IsApplicable(PolicyData _)
            => true;


        public IEnumerable<TravelerItem> GenerateItems(PolicyData data)
            => new List<TravelerItem>
            {
                new("Pants",Math.Min(data.Days,MaximumQunatityOfClothes)),
                new("Socks",Math.Min(data.Days,MaximumQunatityOfClothes)),
                new("T-Shirt",Math.Min(data.Days,MaximumQunatityOfClothes)),
                new("Trousers",data.Days <7 ? 1u : 2u),
                new("Shampoo",1),
                new("Toothbrush",1),
                new("Thoothpaste",1),
                new("Towel",1),
                new("Bag Pack",1),
                new("Passport",1),
                new("Phonecharger",1)
            };
    }
}
