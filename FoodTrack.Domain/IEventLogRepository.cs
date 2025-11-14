using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Domain
{
    public interface IEventLogRepository
    {
        void Add(EventLog log);
        IEnumerable<EventLog> GetByOrder(Guid orderId);
    }
}
