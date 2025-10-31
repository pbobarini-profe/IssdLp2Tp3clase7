using Datos;
using Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NDetallePedidos
    {
        public static void Create(DetallePedidos p)
        {
            try
            {
                DDetallePedidos.Create(p);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public static void Update(DetallePedidos p)
        {
            try
            {
                DDetallePedidos.Update(p);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public static void Delete(Guid id)
        {
            try
            {
                DDetallePedidos.Delete(id);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public static List<DetallePedidos> Get()
        {
            try
            {
                return DDetallePedidos.GetAll();
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public static List<DetallePedidos> GetById(Pedidos p)
        {
            try
            {
                return DDetallePedidos.GetById(p);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public static List<DtoDetallePedidos> GetDto(Pedidos p)
        {
            try
            {
                List<DetallePedidos> detalle = DDetallePedidos.GetById(p);
                List<DtoDetallePedidos> lista = new List<DtoDetallePedidos>();
                foreach (var item in DDetallePedidos.GetById(p))
                {
                    DtoDetallePedidos dto = new DtoDetallePedidos
                    {
                        Id = item.Id,
                        Cantidad = item.Cantidad,
                        Subtotal = item.Monto,
                        NombrePlato = item.Plato.Descripcion,
                        PrecioUnitario = item.Plato.Precio
                    };
                    lista.Add(dto);
                }
                return lista;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
