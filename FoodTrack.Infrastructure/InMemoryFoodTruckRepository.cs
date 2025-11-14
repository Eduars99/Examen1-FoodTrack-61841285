using FoodTrack.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Infrastructure
{
    public class InMemoryFoodTruckRepository : IFoodTruckRepository
    {
        private readonly List<FoodTruck> _foodTrucks = new();

        public void Add(FoodTruck foodTruck)
        {
            _foodTrucks.Add(foodTruck);
        }

        public IEnumerable<FoodTruck> GetAll()
        {
            return _foodTrucks;
        }

        public FoodTruck? GetById(Guid id)
        {
            return _foodTrucks.FirstOrDefault(f => f.Id == id);
        }
    }
}
