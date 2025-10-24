using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Infrastructre.EF.Models
{
    internal class DestinationReadModel
    {
        public string City { get; set; }

        public string Country { get; set; } 

        public static DestinationReadModel Create(string value)
        {
            var spliLocalization = value.Split(',');
            return new DestinationReadModel
            {
                City = spliLocalization.First(),
                Country = spliLocalization.Last(),
            };
        }

        public override string ToString()
            => $"{City},{Country}";
    }
}
