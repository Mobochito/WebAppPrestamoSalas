using WebAppPrestamoSalas.Models;
using System.Data.SqlClient;
using System.Data;

namespace WebAppPrestamoSalas.Datos
{
    public class UsuarioDA
    {
        string procedimiento = "sp_CRUD_Usuario";
        public List<UsuarioModel> Listar()
        {
            var oLista = new List<UsuarioModel>();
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
                        oLista.Add(new UsuarioModel()
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Usuario = dr["Usuario"].ToString(),
                            Email = dr["Email"].ToString(),
                            Contrasenia = dr["Contrasenia"].ToString(),
                            FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                            FechaModificacion = Convert.ToDateTime(dr["FechaModificacion"])
                        });
                    }
                }
            }
            return oLista;
        }

        public UsuarioModel Obtener(int Id)
        {
            var oObjeto = new UsuarioModel();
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
                        oObjeto.Usuario = dr["Usuario"].ToString();
                        oObjeto.Email = dr["Email"].ToString();
                        oObjeto.Contrasenia = dr["Contrasenia"].ToString();
                        oObjeto.FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]);
                        oObjeto.FechaModificacion = Convert.ToDateTime(dr["FechaModificacion"]);
                    }
                }
            }
            return oObjeto;
        }

        public bool Guardar(UsuarioModel objeto)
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
                    cmd.Parameters.AddWithValue("Id", objeto.Id);
                    cmd.Parameters.AddWithValue("Usuario", objeto.Usuario);
                    cmd.Parameters.AddWithValue("Email", objeto.Email);
                    cmd.Parameters.AddWithValue("Contrasenia", objeto.Contrasenia);
                    cmd.Parameters.AddWithValue("FechaRegistro", objeto.FechaRegistro);
                    cmd.Parameters.AddWithValue("FechaModificacion", objeto.FechaModificacion);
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

        public bool Editar(UsuarioModel objeto)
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
                    cmd.Parameters.AddWithValue("Usuario", objeto.Usuario);
                    cmd.Parameters.AddWithValue("Email", objeto.Email);
                    cmd.Parameters.AddWithValue("Contrasenia", objeto.Contrasenia);
                    cmd.Parameters.AddWithValue("FechaRegistro", objeto.FechaRegistro);
                    cmd.Parameters.AddWithValue("FechaModificacion", objeto.FechaModificacion);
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
