using FoodTrack.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Infrastructure
{
    public class InMemoryEventLogRepository : IEventLogRepository
    {
        private readonly List<EventLog> _logs = new();

        public void Add(EventLog log)
        {
            _logs.Add(log);
        }

        public IEnumerable<EventLog> GetByOrder(Guid orderId)
        {
            return _logs.Where(l => l.OrderId == orderId);
        }
    }
}
