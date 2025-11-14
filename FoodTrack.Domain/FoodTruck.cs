using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodTrack.Domain
{
    public class FoodTruck
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string UbicacionActual { get; set; } = string.Empty;
    }
}
