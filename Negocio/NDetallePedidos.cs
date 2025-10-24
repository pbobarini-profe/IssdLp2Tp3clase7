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
        //public static void Update(Pedidos p)
        //{
        //    try
        //    {
        //        DPedidos.Update(p);
        //    }
        //    catch (Exception e)
        //    {
        //        throw e;
        //    }
        //}
        //public static void Delete(Guid id)
        //{
        //    try
        //    {
        //        DPedidos.Delete(id);
        //    }
        //    catch (Exception e)
        //    {
        //        throw e;
        //    }
        //}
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
    }
}
