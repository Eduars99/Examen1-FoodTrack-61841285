using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Domain
{
    public class EventLog
    {
        public Guid OrderId { get; set; }
        public OrderStatus EstadoAnterior { get; set; }
        public OrderStatus EstadoNuevo { get; set; }
        public DateTime Fecha { get; set; }
    }
}
