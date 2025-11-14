using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Domain
{
    public interface IOrderRepository
    {
        Order? GetById(Guid id);
        IEnumerable<Order> GetByFoodTruck(Guid foodTruckId);
        void Add(Order order);
        void Update(Order order);
    }
}
