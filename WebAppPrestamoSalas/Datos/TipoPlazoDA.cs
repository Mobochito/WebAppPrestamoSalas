using WebAppPrestamoSalas.Models;
using System.Data.SqlClient;
using System.Data;
namespace WebAppPrestamoSalas.Datos
{
    public class TipoPlazoDA
    {
        private string procedimiento = "sp_CRUD_TipoPlazo";

        public List<TipoPlazoModel> Listar()
        {
            var oLista = new List<TipoPlazoModel>();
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
                        oLista.Add(new TipoPlazoModel()
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Nombre = dr["Nombre"].ToString()!,
                            CantidadDias = Convert.ToInt32(dr["CantidadDias"]),
                            FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                            FechaModificacion = Convert.ToDateTime(dr["FechaModificacion"])
                        });
                    }
                }
            }
            return oLista;
        }

        public TipoPlazoModel Obtener(int Id)
        {
            var oObjeto = new TipoPlazoModel();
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
                        oObjeto.CantidadDias = Convert.ToInt32(dr["CantidadDias"]);
                        oObjeto.FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]);
                        oObjeto.FechaModificacion = Convert.ToDateTime(dr["FechaModificacion"]);
                    }
                }
            }
            return oObjeto;
        }

        public bool Guardar(TipoPlazoModel objeto)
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
                    cmd.Parameters.AddWithValue("CantidadDias", objeto.CantidadDias);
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

        public bool Editar(TipoPlazoModel objeto)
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
                    cmd.Parameters.AddWithValue("CantidadDias", objeto.CantidadDias);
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
