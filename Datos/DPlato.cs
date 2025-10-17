using Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DPlato
    {
        public static void Create(Plato p)
        {
            //definimo instruccion SQL
            string sql = @"
                    INSERT INTO Platos (Id, Descripcion, Precio)
                    VALUES (@Id, @Descripcion, @Precio)
                ";
            //creamos SqlConnection
            using (SqlConnection cn = Db.GetConnection())
            {
                //Creamos SqlCommand
                using (SqlCommand cmd = new SqlCommand(sql, cn)) { 
                
                    // Definimos los parametros que esta en el SQL
                    cmd.Parameters.Add("@Id", System.Data.SqlDbType.UniqueIdentifier).Value = p.Id;
                    cmd.Parameters.Add("@Descripcion", System.Data.SqlDbType.NVarChar).Value = p.Descripcion;
                    cmd.Parameters.Add("@Precio", System.Data.SqlDbType.Decimal).Value = p.Precio;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static List<Plato> GetAll()
        {
            List<Plato> lista = new List<Plato>();
            string sql = @"Select * from Platos Order By Precio";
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
                            Plato p = new Plato
                            {
                                Id= reader.GetGuid(0),
                                Descripcion= reader.GetString(1),
                                Precio = reader.GetDecimal(2)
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
            string sql = @"Delete from Platos Where Id = @Id";
            using (SqlConnection cn = Db.GetConnection()) {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@Id", System.Data.SqlDbType.UniqueIdentifier).Value = id;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static void Update(Plato p)
        {
            //definimo instruccion SQL
            string sql = @"
                    UPDATE Platos SET
                    Descripcion = @Descripcion,
                    Precio = @Precio
                    WHERE Id = @Id
                ";
            //creamos SqlConnection
            using (SqlConnection cn = Db.GetConnection())
            {
                //Creamos SqlCommand
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {

                    // Definimos los parametros que esta en el SQL
                    cmd.Parameters.Add("@Id", System.Data.SqlDbType.UniqueIdentifier).Value = p.Id;
                    cmd.Parameters.Add("@Descripcion", System.Data.SqlDbType.NVarChar).Value = p.Descripcion;
                    cmd.Parameters.Add("@Precio", System.Data.SqlDbType.Decimal).Value = p.Precio;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
