using Datos;
using Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NPedidos
    {
        public static void Create(Pedidos p)
        {
            try
            {
                DPedidos.Create(p);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public static void Update(Pedidos p)
        {
            try
            {
                DPedidos.Update(p);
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
                DPedidos.Delete(id);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public static List<Pedidos> Get()
        {
            try
            {
                return DPedidos.GetAll();
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
