using Datos;
using Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NPlato
    {
        public static void Create(Plato p)
        {
            try
            {
                DPlato.Create(p);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public static void Update(Plato p)
        {
            try
            {
                DPlato.Update(p);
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
                DPlato.Delete(id);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public static List<Plato> Get()
        {
            try
            {
                return DPlato.GetAll();
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
