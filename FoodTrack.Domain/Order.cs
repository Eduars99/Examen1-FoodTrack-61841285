using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Domain
{
    public class Order
    {
        public Guid Id { get; set; }
        public Guid FoodTruckId { get; set; }
        public List<OrderItem> Items { get; set; } = new();
        public OrderStatus Estado { get; private set; } = OrderStatus.Creada;
        public decimal Total { get; private set; }
        public DateTime Timestamp { get; set; }

        public void CalcularTotal()
        {
            Total = Items.Sum(i => i.Subtotal);
        }

        public void CambiarEstado(OrderStatus nuevoEstado)
        {
            // Aquí podrías meter reglas, ej: no saltar de Creada a Entregada directamente
            Estado = nuevoEstado;
        }
    }
}
