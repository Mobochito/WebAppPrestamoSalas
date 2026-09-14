using WebAppPrestamoSalas.Models;
using System.Data.SqlClient;
using System.Data;
namespace WebAppPrestamoSalas.Datos
{
    public class SolicitudDetDA
    {
        private string procedimiento = "sp_CRUD_SolicitudDet";

        public List<SolicitudDetModel> Listar()
        {
            var oLista = new List<SolicitudDetModel>();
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
                        oLista.Add(new SolicitudDetModel()
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            IdSolicitudCab = Convert.ToInt32(dr["IdSolicitudCab"]),
                            Fecha = Convert.ToDateTime(dr["Fecha"]),
                            Monto = Convert.ToDecimal(dr["Monto"]),
                            bstPagado = Convert.ToBoolean(dr["bstPagado"]),
                            IdEstado = Convert.ToInt32(dr["IdEstado"]),
                            Observacion = dr["Observacion"].ToString()!,
                            FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                            FechaModificacion = Convert.ToDateTime(dr["FechaModificacion"])
                        });
                    }
                }
            }
            return oLista;
        }

        public List<SolicitudDetModel> Listar(int idSolicitudCab)
        {
            var oLista = new List<SolicitudDetModel>();
            var cn = new Conexion();
            using (var conexion = new SqlConnection(cn.getCadenaSQL()))
            {
                conexion.Open();
                SqlCommand cmd = new SqlCommand(procedimiento, conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("Opcion", "READ_BY_ID_PRESTAMO");
                cmd.Parameters.AddWithValue("IdSolicitudCab", idSolicitudCab);
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        oLista.Add(new SolicitudDetModel()
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            IdSolicitudCab = Convert.ToInt32(dr["IdSolicitudCab"]),
                            Fecha = Convert.ToDateTime(dr["Fecha"]),
                            Monto = Convert.ToDecimal(dr["Monto"]),
                            bstPagado = Convert.ToBoolean(dr["bstPagado"]),
                            IdEstado = Convert.ToInt32(dr["IdEstado"]),
                            Observacion = dr["Observacion"].ToString()!,
                            FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                            FechaModificacion = Convert.ToDateTime(dr["FechaModificacion"]),
                            Capital = Convert.ToDecimal(dr["Capital"]),
                            Interes = Convert.ToDecimal(dr["Interes"]),
                            IdRenovacion = Convert.ToInt32(dr["IdRenovacion"])
                        });
                    }
                }
            }
            return oLista;
        }
        public SolicitudDetModel Obtener(int Id)
        {
            var oObjeto = new SolicitudDetModel();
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
                        oObjeto.IdSolicitudCab = Convert.ToInt32(dr["IdSolicitudCab"]);
                        oObjeto.Fecha = Convert.ToDateTime(dr["Fecha"]);
                        oObjeto.Monto = Convert.ToDecimal(dr["Monto"]);
                        oObjeto.bstPagado = Convert.ToBoolean(dr["bstPagado"]);
                        oObjeto.IdEstado = Convert.ToInt32(dr["IdEstado"]);
                        oObjeto.Observacion = dr["Observacion"].ToString()!;
                        oObjeto.FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]);
                        oObjeto.FechaModificacion = Convert.ToDateTime(dr["FechaModificacion"]);
                    }
                }
            }
            return oObjeto;
        }


        public List<SolicitudDetTargetViewModel> ListarPorSolicitud(int idSolicitudCab)
        {
            var lista = new List<SolicitudDetTargetViewModel>();
            var cn = new Conexion();

            using (var conexion = new SqlConnection(cn.getCadenaSQL()))
            {
                conexion.Open();
                SqlCommand cmd = new SqlCommand(procedimiento, conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("Opcion", "READ_BY_TARGET");
                cmd.Parameters.AddWithValue("IdSolicitudCab", idSolicitudCab);

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var item = new SolicitudDetTargetViewModel
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            IdSolicitudCab = Convert.ToInt32(dr["IdSolicitudCab"]),
                            Linea = Convert.ToInt32(dr["Linea"]),
                            Fecha = Convert.ToDateTime(dr["Fecha"]),
                            Capital = Convert.ToDecimal(dr["Capital"]),
                            Interes = Convert.ToDecimal(dr["Interes"]),
                            Monto = Convert.ToDecimal(dr["Monto"]),
                            Estado = dr["Estado"].ToString(),
                            Observacion = dr["Observacion"].ToString(),
                            IdRenovacion = dr["IdRenovacion"] != DBNull.Value ? Convert.ToInt32(dr["IdRenovacion"]) : (int?)null,
                            FechaRenovacion = dr["FechaRenovacion"] != DBNull.Value ? Convert.ToDateTime(dr["FechaRenovacion"]) : (DateTime?)null
                        };
                        lista.Add(item);
                    }
                }
            }
            return lista;
        }
        public bool Guardar(SolicitudDetModel objeto)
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
                    cmd.Parameters.AddWithValue("IdSolicitudCab", objeto.IdSolicitudCab);
                    cmd.Parameters.AddWithValue("Fecha", objeto.Fecha);
                    cmd.Parameters.AddWithValue("Monto", objeto.Monto);
                    cmd.Parameters.AddWithValue("bstPagado", objeto.bstPagado);
                    cmd.Parameters.AddWithValue("IdEstado", objeto.IdEstado);
                    cmd.Parameters.AddWithValue("Observacion", objeto.Observacion);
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

        public bool Editar(SolicitudDetModel objeto)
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
                    cmd.Parameters.AddWithValue("IdSolicitudCab", objeto.IdSolicitudCab);
                    cmd.Parameters.AddWithValue("Fecha", objeto.Fecha);
                    cmd.Parameters.AddWithValue("Monto", objeto.Monto);
                    cmd.Parameters.AddWithValue("bstPagado", objeto.bstPagado);
                    cmd.Parameters.AddWithValue("IdEstado", objeto.IdEstado);
                    cmd.Parameters.AddWithValue("Observacion", objeto.Observacion);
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
