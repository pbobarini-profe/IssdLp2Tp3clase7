using Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DDetallePedidos
    {
        public static List<DetallePedidos> GetAll()
        {
            List<DetallePedidos> lista = new List<DetallePedidos>();
            string sql = @"Select * from Platos Order By Precio";
            List<Pedidos> pedidos = DPedidos.GetAll();
            List<Plato> platos = DPlato.GetAll();
            //creamos SqlConnection
            using (SqlConnection cn = Db.GetConnection())
            {
                //Creamos SqlCommand
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cn.Open();
                    //Creamos objeto SqlDataReader
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        //Iterando cada registro
                        while (reader.Read())
                        {
                            Guid idPedidos = reader.GetGuid(1);
                            Guid idPlatos = reader.GetGuid(2);

                            DetallePedidos p = new DetallePedidos
                            {
                                Id = reader.GetGuid(0),
                                Cantidad = reader.GetInt32(3),
                                Monto = reader.GetDecimal(4),
                                Plato = platos.FirstOrDefault(pl => pl.Id == idPlatos),
                                Pedidos = pedidos.FirstOrDefault(pe =>  pe.Id == idPedidos)
                            };
                            lista.Add(p);
                        }
                    }
                }
            }
            return lista;
        }
    }
}
