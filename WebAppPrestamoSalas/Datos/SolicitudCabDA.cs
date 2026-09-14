using WebAppPrestamoSalas.Models;
using System.Data.SqlClient;
using System.Data;

namespace WebAppPrestamoSalas.Datos
{


    public class SolicitudCabDA
    {
        private string procedimiento = "sp_CRUD_SolicitudCab";

        public List<ListaSolicitudViewModel> Listar()
        {
            var oLista = new List<ListaSolicitudViewModel>();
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
                        oLista.Add(new ListaSolicitudViewModel()
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Fecha = Convert.ToDateTime(dr["Fecha"]),
                            Nombre = dr["Nombre"].ToString(),
                            Monto = Convert.ToDecimal(dr["Monto"]),
                            Plazo = Convert.ToInt32(dr["Plazo"]),
                            TipoPlazo = dr["TipoPlazo"].ToString(),
                            PorcentajeInteres = Convert.ToDecimal(dr["PorcentajeInteres"]),
                            Estado = dr["Estado"].ToString(),
                            ProcedenciaCapital = dr["ProcedenciaCapital"].ToString()

                        });
                    }
                }
            }
            return oLista;
        }

        public List<SolicitudCabModel> ListarActivos(int IdPersona)
        {
            var oLista = new List<SolicitudCabModel>();
            var cn = new Conexion();
            using (var conexion = new SqlConnection(cn.getCadenaSQL()))
            {
                conexion.Open();
                SqlCommand cmd = new SqlCommand(procedimiento, conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("Opcion", "READ_BY_PERSONA");
                cmd.Parameters.AddWithValue("IdPersona", IdPersona);

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        oLista.Add(new SolicitudCabModel()
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            IdPersona = Convert.ToInt32(dr["IdPersona"]),
                            Monto = Convert.ToDecimal(dr["Monto"]),
                            Plazo = Convert.ToInt32(dr["Plazo"]),
                            IdTipoPlazo = Convert.ToInt32(dr["IdTipoPlazo"]),
                            PorcentajeInteres = Convert.ToDecimal(dr["PorcentajeInteres"]),
                            Fecha = Convert.ToDateTime(dr["Fecha"]),
                            Observación = dr["Observación"].ToString()!,
                            IdEstado = Convert.ToInt32(dr["IdEstado"]),
                            FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                            FechaModificacion = Convert.ToDateTime(dr["FechaModificacion"])

                        });
                    }
                }
            }
            return oLista;
        }

        public SolicitudCabModel Obtener(int Id)
        {
            var oObjeto = new SolicitudCabModel();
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
                        oObjeto.IdPersona = Convert.ToInt32(dr["IdPersona"]);
                        oObjeto.Monto = Convert.ToDecimal(dr["Monto"]);
                        oObjeto.Plazo = Convert.ToInt32(dr["Plazo"]);
                        oObjeto.IdTipoPlazo = Convert.ToInt32(dr["IdTipoPlazo"]);
                        oObjeto.PorcentajeInteres = Convert.ToDecimal(dr["PorcentajeInteres"]);
                        oObjeto.Fecha = Convert.ToDateTime(dr["Fecha"]);
                        oObjeto.Observación = dr["Observación"].ToString()!;
                        oObjeto.IdEstado = Convert.ToInt32(dr["IdEstado"]);
                        oObjeto.FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]);
                        oObjeto.FechaModificacion = Convert.ToDateTime(dr["FechaModificacion"]);
                    }
                }
            }
            return oObjeto;
        }

        public SolicitudCabTargetViewModel ObtenerTarget(int Id)
        {
            var oObjeto = new SolicitudCabTargetViewModel();
            var cn = new Conexion();

            using (var conexion = new SqlConnection(cn.getCadenaSQL()))
            {
                conexion.Open();
                SqlCommand cmd = new SqlCommand(procedimiento, conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("Opcion", "READ_BY_TARGET");
                cmd.Parameters.AddWithValue("Id", Id);

                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        oObjeto.Id = Convert.ToInt32(dr["Id"]);
                        oObjeto.Fecha = Convert.ToDateTime(dr["Fecha"]);
                        oObjeto.Nombre = dr["Nombre"].ToString();
                        oObjeto.Monto = Convert.ToDecimal(dr["Monto"]);
                        oObjeto.Plazo = Convert.ToInt32(dr["Plazo"]);
                        oObjeto.TipoPlazo = dr["TipoPlazo"].ToString();
                        oObjeto.PorcentajeInteres = Convert.ToDecimal(dr["PorcentajeInteres"]);
                        oObjeto.Estado = dr["Estado"].ToString();
                        oObjeto.ProcedenciaCapital = dr["ProcedenciaCapital"].ToString();
                        oObjeto.Observación = dr["Observación"].ToString();
                    }
                }
            }
            return oObjeto;
        }


        public bool Guardar(SolicitudCabModel objeto)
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
                    cmd.Parameters.AddWithValue("IdPersona", objeto.IdPersona);
                    cmd.Parameters.AddWithValue("Monto", objeto.Monto);
                    cmd.Parameters.AddWithValue("Plazo", objeto.Plazo);
                    cmd.Parameters.AddWithValue("IdTipoPlazo", objeto.IdTipoPlazo);
                    cmd.Parameters.AddWithValue("PorcentajeInteres", objeto.PorcentajeInteres);
                    cmd.Parameters.AddWithValue("Fecha", objeto.Fecha);
                    cmd.Parameters.AddWithValue("Observación", objeto.Observación);
                    cmd.Parameters.AddWithValue("IdEstado", objeto.IdEstado);
                    cmd.Parameters.AddWithValue("IdProcedenciaCapital", objeto.IdProcedenciaCapital);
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

        public bool Editar(SolicitudCabModel objeto)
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
                    cmd.Parameters.AddWithValue("IdPersona", objeto.IdPersona);
                    cmd.Parameters.AddWithValue("Monto", objeto.Monto);
                    cmd.Parameters.AddWithValue("Plazo", objeto.Plazo);
                    cmd.Parameters.AddWithValue("IdTipoPlazo", objeto.IdTipoPlazo);
                    cmd.Parameters.AddWithValue("PorcentajeInteres", objeto.PorcentajeInteres);
                    cmd.Parameters.AddWithValue("Fecha", objeto.Fecha);
                    cmd.Parameters.AddWithValue("Observación", objeto.Observación);
                    cmd.Parameters.AddWithValue("IdEstado", objeto.IdEstado);
                    cmd.Parameters.AddWithValue("IdProcedenciaCapital", objeto.IdProcedenciaCapital);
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
        public bool EditarObservacion(int idSolicitudCab, string observacion)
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
                    cmd.Parameters.AddWithValue("Opcion", "UPDATE_OBSERVACION");
                    cmd.Parameters.AddWithValue("Id", idSolicitudCab);
                    cmd.Parameters.AddWithValue("Observación", observacion);
                    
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

        public bool GuardarTransaccional(SolicitudViewModel model)
        {
            bool result = false;
            var cn = new Conexion();

            using (var conexion = new SqlConnection(cn.getCadenaSQL()))
            {
                conexion.Open();
                // Iniciamos la transacción
                using (var transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        // 1. Registrar Cabecera
                        int idCabeceraGenerado = 0;
                        using (var cmdCab = new SqlCommand("sp_CRUD_SolicitudCab", conexion, transaccion))
                        {
                            cmdCab.CommandType = CommandType.StoredProcedure;
                            cmdCab.Parameters.AddWithValue("Opcion", "CREATE");
                            cmdCab.Parameters.AddWithValue("IdPersona", model.Cabecera.IdPersona);
                            cmdCab.Parameters.AddWithValue("Monto", model.Cabecera.Monto);
                            cmdCab.Parameters.AddWithValue("Plazo", model.Cabecera.Plazo);
                            cmdCab.Parameters.AddWithValue("IdTipoPlazo", model.Cabecera.IdTipoPlazo);
                            cmdCab.Parameters.AddWithValue("PorcentajeInteres", model.Cabecera.PorcentajeInteres);
                            cmdCab.Parameters.AddWithValue("Fecha", model.Cabecera.Fecha);
                            cmdCab.Parameters.AddWithValue("Observación", model.Cabecera.Observación);
                            cmdCab.Parameters.AddWithValue("IdEstado", model.Cabecera.IdEstado);
                            cmdCab.Parameters.AddWithValue("IdProcedenciaCapital", model.Cabecera.IdProcedenciaCapital);

                            // Capturamos el SCOPE_IDENTITY() enviado por el SP
                            idCabeceraGenerado = Convert.ToInt32(cmdCab.ExecuteScalar());
                        }

                        // 2. Registrar Detalles
                        foreach (var det in model.Detalles)
                        {
                            using (var cmdDet = new SqlCommand("sp_CRUD_SolicitudDet", conexion, transaccion))
                            {
                                cmdDet.CommandType = CommandType.StoredProcedure;
                                cmdDet.Parameters.AddWithValue("Opcion", "CREATE");
                                cmdDet.Parameters.AddWithValue("IdSolicitudCab", idCabeceraGenerado); // ID vinculado
                                cmdDet.Parameters.AddWithValue("Fecha", det.Fecha);
                                cmdDet.Parameters.AddWithValue("Capital", det.Capital);
                                cmdDet.Parameters.AddWithValue("Interes", det.Interes);
                                cmdDet.Parameters.AddWithValue("Monto", det.Monto);
                                cmdDet.Parameters.AddWithValue("bstPagado", false);
                                cmdDet.Parameters.AddWithValue("IdEstado", det.IdEstado);
                                cmdDet.Parameters.AddWithValue("Observacion", det.Observacion);
                                cmdDet.Parameters.AddWithValue("IdRenovacion", det.IdRenovacion);

                                cmdDet.ExecuteNonQuery();
                            }
                        }

                        // Si todo sale bien, confirmamos en la base de datos
                        transaccion.Commit();
                        result = true;
                    }
                    catch (Exception)
                    {
                        // Si algo falla, revertimos absolutamente todo
                        transaccion.Rollback();
                        result = false;
                    }
                }
            }
            return result;
        }
    }
}
