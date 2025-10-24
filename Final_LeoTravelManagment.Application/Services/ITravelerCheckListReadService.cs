using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_LeoTravelManagment.Application.Services
{
    public interface ITravelerCheckListReadService
    {
        Task<bool> ExistsByNameAsync(string name);
    }
}
