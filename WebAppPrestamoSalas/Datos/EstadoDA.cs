using WebAppPrestamoSalas.Models;
using System.Data.SqlClient;
using System.Data;
namespace WebAppPrestamoSalas.Datos
{


    public class EstadoDA
    {
        private string procedimiento = "sp_CRUD_Estado";

        public List<EstadoModel> Listar()
        {
            var oLista = new List<EstadoModel>();
            var cn = new Conexion();
            using (var conexion = new SqlConnection(cn.getCadenaSQL()))
            {
                conexion.Open();
                SqlCommand cmd = new SqlCommand(procedimiento, conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("Opcion", "READ_ALL");
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        oLista.Add(new EstadoModel()
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Nombre = dr["Nombre"].ToString()!,
                            bstAplicaParaCabecera = Convert.ToBoolean(dr["bstAplicaParaCabecera"]),
                            FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                            FechaModificacion = Convert.ToDateTime(dr["FechaModificacion"])
                        });
                    }
                }
            }
            return oLista;
        }

        public EstadoModel Obtener(int Id)
        {
            var oObjeto = new EstadoModel();
            var cn = new Conexion();
            using (var conexion = new SqlConnection(cn.getCadenaSQL()))
            {
                conexion.Open();
                SqlCommand cmd = new SqlCommand(procedimiento, conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("Opcion", "READ_BY_ID");
                cmd.Parameters.AddWithValue("Id", Id);
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        oObjeto.Id = Convert.ToInt32(dr["Id"]);
                        oObjeto.Nombre = dr["Nombre"].ToString()!;
                        oObjeto.bstAplicaParaCabecera = Convert.ToBoolean(dr["bstAplicaParaCabecera"]);
                        oObjeto.FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]);
                        oObjeto.FechaModificacion = Convert.ToDateTime(dr["FechaModificacion"]);
                    }
                }
            }
            return oObjeto;
        }

        public bool Guardar(EstadoModel objeto)
        {
            bool result = false;
            try
            {
                var cn = new Conexion();
                using (var conexion = new SqlConnection(cn.getCadenaSQL()))
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand(procedimiento, conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("Opcion", "CREATE");
                    cmd.Parameters.AddWithValue("Nombre", objeto.Nombre);
                    cmd.Parameters.AddWithValue("bstAplicaParaCabecera", objeto.bstAplicaParaCabecera);
                    cmd.ExecuteNonQuery();
                    result = true;
                }
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
                result = false;
            }
            return result;
        }

        public bool Editar(EstadoModel objeto)
        {
            bool result = false;
            try
            {
                var cn = new Conexion();
                using (var conexion = new SqlConnection(cn.getCadenaSQL()))
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand(procedimiento, conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("Opcion", "UPDATE");
                    cmd.Parameters.AddWithValue("Id", objeto.Id);
                    cmd.Parameters.AddWithValue("Nombre", objeto.Nombre);
                    cmd.Parameters.AddWithValue("bstAplicaParaCabecera", objeto.bstAplicaParaCabecera);
                    cmd.ExecuteNonQuery();
                    result = true;
                }
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
                result = false;
            }
            return result;
        }

        public bool Eliminar(int Id)
        {
            bool result = false;
            try
            {
                var cn = new Conexion();
                using (var conexion = new SqlConnection(cn.getCadenaSQL()))
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand(procedimiento, conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("Opcion", "DELETE");
                    cmd.Parameters.AddWithValue("Id", Id);
                    cmd.ExecuteNonQuery();
                    result = true;
                }
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
                result = false;
            }
            return result;
        }
    }
}
