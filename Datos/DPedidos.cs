using Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DPedidos
    {
        public static void Create(Pedidos p)
        {
            //definimo instruccion SQL
            string sql = $@"
                    INSERT INTO Pedidos (Id, Descripcion, Fecha)
                    VALUES ('{p.Id}', '{p.Descripcion}', '{p.Fecha.Date.ToString("yyyy-MM-dd HH:mm:ss")}')
                ";
            //creamos SqlConnection
            using (SqlConnection cn = Db.GetConnection())
            {
                //Creamos SqlCommand
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    // Definimos los parametros que esta en el SQL

                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static List<Pedidos> GetAll()
        {
            List<Pedidos> lista = new List<Pedidos>();
            string sql = @"Select * from Pedidos Order By Fecha";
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
                            Pedidos p = new Pedidos
                            {
                                Id = reader.GetGuid(0),
                                Descripcion = reader.GetString(2),
                                Fecha = reader.GetDateTime(1)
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
            string sql = $@"Delete from Pedidos Where Id = '{id}'";
            using (SqlConnection cn = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static void Update(Pedidos p)
        {
            //definimo instruccion SQL
            string sql = $@"
                    UPDATE Pedidos SET
                    Descripcion = {p.Descripcion},
                    Fecha = {p.Fecha.Date.ToString("yyyy-MM-dd HH:mm:ss")}
                    WHERE Id = {p.Id}
                ";
            //creamos SqlConnection
            using (SqlConnection cn = Db.GetConnection())
            {
                //Creamos SqlCommand
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
