using System;
using System.Collections.Generic;
//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryFacturacion.Domain;

namespace RepositoryFacturacion.Data
{
    public class ArticuloRepositoryADO : IArticuloRepository
    {
        private SqlConnection _conecction;   /* Por convencion, se usa el guin bajo cuando se define un atributo
                                              * de la clase sin definir sus propierty correspondiente */
        public ArticuloRepositoryADO()
        {
            _conecction = new SqlConnection(Properties.Resources.conexionString);
        }
        public List<Articulo> GetAll()
        {
            List<Articulo>? lst = new List<Articulo>();
            try
            {
                string query = "SP_RECUPERAR_ARTICULOS";                        //string query = "SELECT * FROM T_ARTICULOS";
                _conecction.Open();
                var cmd = new SqlCommand(query, _conecction);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;      //Define que la consulta a la DB es mediante SP
                
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);            // int id = Convert.ToInt32(reader["id"]);
                    string nombre = reader.GetString(1);    // string nombre = Convert.ToString(reader["nombre"]);
                    decimal precio = reader.GetDecimal(2);        // int precio = Convert.ToInt32(reader["precio"]);

                    Articulo oArticulo = new Articulo()     // Mapea un objeto Articulo con los datos traidos de la DB
                    {
                        Id = id,
                        Nombre = nombre,
                        Precio = precio,
                    };
                    lst.Add(oArticulo);
                }
            }
            catch (SqlException)
            {
                lst = null;
            }
            finally
            {
                if (_conecction != null && _conecction.State == System.Data.ConnectionState.Open)
                { 
                    _conecction.Close();
                }
            }
            return lst;
        }

        public Articulo GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Save(Articulo oArticulo)
        {
            bool result = true;
            string query = "SP_GUARDAR_ARTICULO";   //SP definido para INSERT y UPDATE

            try 
            {   if (oArticulo != null)
                {
                    _conecction.Open();
                    var cmd = new SqlCommand(query, _conecction);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", oArticulo.Id);
                    cmd.Parameters.AddWithValue("@nombre", oArticulo.Nombre);
                    cmd.Parameters.AddWithValue("@precio", oArticulo.Precio);
                    result = cmd.ExecuteNonQuery() == 1;  
                        /* ExecuteNonQuery retorna la cantidad filas afectadas.
                           ExecuteNonQuery = 1 -> insert/update con exito! --> result = true
                           ExecuteNonQuery != 0 -> operacion fallida! --> result = false */
                }
            }
            catch (SqlException sqlEx)
            {
                // Gestionar la exception de SQL
            }
            finally 
            {
                if (_conecction != null && _conecction.State == System.Data.ConnectionState.Open)
                {
                    _conecction.Close();
                }

            }
            return result;
        }
        public bool Delete(int Id)
        {
            throw new NotImplementedException();
        }
    }
}
