using FoodTrack.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Application.Services
{
    public class OrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IFoodTruckRepository _foodTruckRepository;
        private readonly IEventLogRepository _eventLogRepository;

        public OrderService(
            IOrderRepository orderRepository,
            IFoodTruckRepository foodTruckRepository,
            IEventLogRepository eventLogRepository)
        {
            _orderRepository = orderRepository;
            _foodTruckRepository = foodTruckRepository;
            _eventLogRepository = eventLogRepository;
        }

        public Order CrearOrden(Guid foodTruckId, List<OrderItem> items)
        {
            var foodTruck = _foodTruckRepository.GetById(foodTruckId);
            if (foodTruck == null)
                throw new Exception("FoodTruck no encontrado");

            var order = new Order
            {
                Id = Guid.NewGuid(),
                FoodTruckId = foodTruckId,
                Items = items,
                Timestamp = DateTime.Now
            };

            order.CalcularTotal();

            _orderRepository.Add(order);

            _eventLogRepository.Add(new EventLog
            {
                OrderId = order.Id,
                EstadoAnterior = OrderStatus.Creada,
                EstadoNuevo = OrderStatus.Creada,
                Fecha = DateTime.Now
            });

            return order;
        }

        public void CambiarEstado(Guid orderId, OrderStatus nuevoEstado)
        {
            var order = _orderRepository.GetById(orderId)
                        ?? throw new Exception("Orden no encontrada");

            var estadoAnterior = order.Estado;
            order.CambiarEstado(nuevoEstado);
            _orderRepository.Update(order);

            _eventLogRepository.Add(new EventLog
            {
                OrderId = order.Id,
                EstadoAnterior = estadoAnterior,
                EstadoNuevo = nuevoEstado,
                Fecha = DateTime.Now
            });
        }

        public IEnumerable<Order> ObtenerOrdenesPorFoodTruck(Guid foodTruckId)
        {
            return _orderRepository.GetByFoodTruck(foodTruckId);
        }
    }
}
