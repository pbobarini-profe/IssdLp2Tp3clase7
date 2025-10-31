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
        public static List<DetallePedidos> GetById(Pedidos pedido)
        {
            List<DetallePedidos> lista = new List<DetallePedidos>();
            string sql = $@"Select * from DetallePedidos where PedidoId ='{pedido.Id}'";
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
                            //otra forma de acceder
                            //reader["Cantidad"];

                            Guid idPlatos = reader.GetGuid(2);

                            DetallePedidos p = new DetallePedidos
                            {
                                Id = reader.GetGuid(0),
                                Cantidad = reader.GetInt32(3),
                                Monto = reader.GetDecimal(4),
                                Plato = platos.FirstOrDefault(pl => pl.Id == idPlatos),
                                Pedidos = pedido
                            };
                            lista.Add(p);
                        }
                    }
                }
            }
            return lista;
        }

        public static List<DetallePedidos> GetAll()
        {
            List<DetallePedidos> lista = new List<DetallePedidos>();
            string sql = @"Select * from DetallePedidos";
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
                            //otra forma de acceder
                            //reader["Cantidad"];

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
        public static void Delete(Guid id)
        {
            string sql = $@"DELETE FROM DetallePedidos where id = '{id}'";
            using (SqlConnection cn = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static void Update(DetallePedidos p)
        {
            string sql = @"
                    UPDATE DetallePedidos
                    SET PedidoId = @PedidoId,
                        PlatoId = @PlatoId,
                        Cantidad = @Cantidad,
                        Monto = @Monto
                    WHERE Id = @Id
                ";
            using (SqlConnection cn = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@Id", System.Data.SqlDbType.UniqueIdentifier).Value = p.Id;
                    cmd.Parameters.Add("@PedidoId", System.Data.SqlDbType.UniqueIdentifier).Value = p.Pedidos.Id;
                    cmd.Parameters.Add("@PlatoId", System.Data.SqlDbType.UniqueIdentifier).Value = p.Plato.Id;
                    cmd.Parameters.Add("@Cantidad", System.Data.SqlDbType.Int).Value = p.Cantidad;
                    cmd.Parameters.Add("@Monto", System.Data.SqlDbType.Decimal).Value = p.Monto;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static void Create(DetallePedidos p)
        {
            //definimo instruccion SQL
            string sql = @"
                    INSERT INTO DetallePedidos (Id, PedidoId, PlatoId, Cantidad, Monto)
                    VALUES (@Id, @PedidoId, @PlatoId, @Cantidad, @Monto)
                ";
            //creamos SqlConnection
            using (SqlConnection cn = Db.GetConnection())
            {
                //Creamos SqlCommand
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {

                    // Definimos los parametros que esta en el SQL
                    cmd.Parameters.Add("@Id", System.Data.SqlDbType.UniqueIdentifier).Value = p.Id;
                    cmd.Parameters.Add("@PedidoId", System.Data.SqlDbType.UniqueIdentifier).Value = p.Pedidos.Id;
                    cmd.Parameters.Add("@PlatoId", System.Data.SqlDbType.UniqueIdentifier).Value = p.Plato.Id;
                    cmd.Parameters.Add("@Cantidad", System.Data.SqlDbType.Int).Value = p.Cantidad;
                    cmd.Parameters.Add("@Monto", System.Data.SqlDbType.Decimal).Value = p.Monto;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
