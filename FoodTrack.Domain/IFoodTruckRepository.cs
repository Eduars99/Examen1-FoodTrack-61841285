using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Domain
{
    public interface IFoodTruckRepository
    {
        FoodTruck? GetById(Guid id);
        IEnumerable<FoodTruck> GetAll();
        void Add(FoodTruck foodTruck);
    }
}
