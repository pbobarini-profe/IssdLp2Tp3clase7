using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos
{
    public class DetallePedidos
    {
        public Guid Id { get; set; }
        public Pedidos Pedidos { get; set; }
        public Plato Plato { get; set; }
        public int Cantidad { get; set; }   
        public decimal Monto { get; set; }
    }
}
