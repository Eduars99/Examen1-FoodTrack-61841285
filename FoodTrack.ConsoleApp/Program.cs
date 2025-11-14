using FoodTrack.Application;
using FoodTrack.Application.Services;
using FoodTrack.Domain;
using FoodTrack.Infrastructure;

Console.WriteLine("=== FoodTrack Demo ===");

// 1. Crear repositorios en memoria
var foodTruckRepo = new InMemoryFoodTruckRepository();
var orderRepo = new InMemoryOrderRepository();
var eventLogRepo = new InMemoryEventLogRepository();

// 2. Sembrar un FoodTruck
var foodTruck = new FoodTruck
{
    Id = Guid.NewGuid(),
    Nombre = "Tacos El Edu",
    UbicacionActual = "Parque Central"
};
foodTruckRepo.Add(foodTruck);

// 3. Crear el servicio de órdenes
var orderService = new OrderService(orderRepo, foodTruckRepo, eventLogRepo);

// 4. Crear una orden
var items = new List<OrderItem>
{
    new OrderItem { Nombre = "Taco de asada", Precio = 50, Cantidad = 2 },
    new OrderItem { Nombre = "Refresco", Precio = 30, Cantidad = 1 }
};

var order = orderService.CrearOrden(foodTruck.Id, items);

Console.WriteLine($"Orden creada: {order.Id}");
Console.WriteLine($"Total: {order.Total}");
Console.WriteLine($"Estado: {order.Estado}");

// 5. Cambiar estado
orderService.CambiarEstado(order.Id, OrderStatus.EnPreparacion);
orderService.CambiarEstado(order.Id, OrderStatus.Lista);
orderService.CambiarEstado(order.Id, OrderStatus.Entregada);

Console.WriteLine("Estado final de la orden: " + orderRepo.GetById(order.Id)!.Estado);

// 6. Listar órdenes por FoodTruck
var ordenesFoodTruck = orderService.ObtenerOrdenesPorFoodTruck(foodTruck.Id);

Console.WriteLine($"\nÓrdenes del FoodTruck {foodTruck.Nombre}:");
foreach (var o in ordenesFoodTruck)
{
    Console.WriteLine($" - {o.Id} | Estado: {o.Estado} | Total: {o.Total}");
}

// 7. Mostrar logs de eventos
Console.WriteLine("\nHistorial de cambios de estado:");
var logs = eventLogRepo.GetByOrder(order.Id);
foreach (var log in logs)
{
    Console.WriteLine($"[{log.Fecha}] {log.EstadoAnterior} -> {log.EstadoNuevo}");
}

Console.WriteLine("\nPresiona una tecla para salir...");
Console.ReadKey();