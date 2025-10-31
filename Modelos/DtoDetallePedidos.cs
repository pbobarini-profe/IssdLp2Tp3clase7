using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos
{
    public class DtoDetallePedidos
    {
        public Guid Id { get; set; }
        public int Cantidad { get; set; }
        public string NombrePlato { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}
