using WebAppPrestamoSalas.Models;
using System.Data.SqlClient;
using System.Data;

namespace WebAppPrestamoSalas.Datos
{
     public class RenovacionDA
    {
        private string procedimiento = "sp_CRUD_Renovacion";

        //public List<RenovacionModel> Listar()
        //{
        //    var oLista = new List<RenovacionModel>();
        //    var cn = new Conexion();
        //    using (var conexion = new SqlConnection(cn.getCadenaSQL()))
        //    {
        //        conexion.Open();
        //        SqlCommand cmd = new SqlCommand(procedimiento, conexion);
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("Opcion", "READ_ALL");
        //        using (var dr = cmd.ExecuteReader())
        //        {
        //            while (dr.Read())
        //            {
        //                oLista.Add(new RenovacionModel()
        //                {
        //                    Id = Convert.ToInt32(dr["Id"]),
        //                    IdSolicitudCab = Convert.ToInt32(dr["IdSolicitudCab"]),
        //                    Plazo = Convert.ToInt32(dr["Plazo"]),
        //                    IdTipoPlazo = Convert.ToInt32(dr["IdTipoPlazo"]),
        //                    FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
        //                });
        //            }
        //        }
        //    }
        //    return oLista;
        //}


        public List<ListaRenovacionViewModel> Listar()
        {
            var oLista = new List<ListaRenovacionViewModel>();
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
                        oLista.Add(new ListaRenovacionViewModel()
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            FechaSolicitud = Convert.ToDateTime(dr["FechaSolicitud"]),
                            FechaRenovacion = Convert.ToDateTime(dr["FechaRenovacion"]),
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
        public RenovacionModel Obtener(int Id)
        {
            var oObjeto = new RenovacionModel();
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
                        oObjeto.Plazo = Convert.ToInt32(dr["Plazo"]);
                        oObjeto.IdTipoPlazo = Convert.ToInt32(dr["IdTipoPlazo"]);
                        oObjeto.FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]);
                        oObjeto.Observacion = dr["Observacion"].ToString();
                    }
                }
            }
            return oObjeto;
        }


        public bool Guardar(RenovacionModel objeto)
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
                    cmd.Parameters.AddWithValue("Plazo", objeto.Plazo);
                    cmd.Parameters.AddWithValue("IdTipoPlazo", objeto.IdTipoPlazo);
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

        public bool Editar(RenovacionModel objeto)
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
                    cmd.Parameters.AddWithValue("Plazo", objeto.Plazo);
                    cmd.Parameters.AddWithValue("IdTipoPlazo", objeto.IdTipoPlazo);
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

        public bool GuardarTransaccion(RenovacionViewModel model)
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
                            if (model.Cabecera.Id > 0)
                            {
                                cmdCab.Parameters.AddWithValue("Opcion", "UPDATE");
                            }
                            else
                            {
                                cmdCab.Parameters.AddWithValue("Opcion", "CREATE");
                            }
                            cmdCab.Parameters.AddWithValue("Id", model.Cabecera.Id);
                            cmdCab.Parameters.AddWithValue("IdPersona", model.Cabecera.IdPersona);
                            cmdCab.Parameters.AddWithValue("Monto", model.Cabecera.Monto);
                            cmdCab.Parameters.AddWithValue("Plazo", model.Cabecera.Plazo);
                            cmdCab.Parameters.AddWithValue("IdTipoPlazo", model.Cabecera.IdTipoPlazo);
                            cmdCab.Parameters.AddWithValue("PorcentajeInteres", model.Cabecera.PorcentajeInteres);
                            cmdCab.Parameters.AddWithValue("Fecha", model.Cabecera.Fecha);
                            cmdCab.Parameters.AddWithValue("Observación", model.Cabecera.Observación);
                            cmdCab.Parameters.AddWithValue("IdEstado", model.Cabecera.IdEstado);
                            cmdCab.Parameters.AddWithValue("IdProcedenciaCapital", model.Cabecera.IdProcedenciaCapital);

                            if (model.Cabecera.Id == 0)
                            {
                                // Capturamos el SCOPE_IDENTITY() enviado por el SP
                                idCabeceraGenerado = Convert.ToInt32(cmdCab.ExecuteScalar());
                            }
                            else
                            {
                                idCabeceraGenerado = model.Cabecera.Id;
                                cmdCab.ExecuteNonQuery();
                            }
                           
                            
                        }

                        // 2. Registrar Renovación
                        int idRenovacion = 0;
                        using (var cmdRenovacion = new SqlCommand(procedimiento, conexion, transaccion))
                        {
                            cmdRenovacion.CommandType = CommandType.StoredProcedure;
                            if (model.Renovacion.Id > 0)
                            {
                                cmdRenovacion.Parameters.AddWithValue("Opcion", "UPDATE");
                            }
                            else
                            {
                                cmdRenovacion.Parameters.AddWithValue("Opcion", "CREATE");
                            }
                            cmdRenovacion.Parameters.AddWithValue("IdSolicitudCab", idCabeceraGenerado);
                            cmdRenovacion.Parameters.AddWithValue("Plazo", model.Renovacion.Plazo);
                            cmdRenovacion.Parameters.AddWithValue("IdTipoPlazo", model.Renovacion.IdTipoPlazo);
                            cmdRenovacion.Parameters.AddWithValue("Observacion", model.Renovacion.Observacion);
                            if (model.Renovacion.Id == 0)
                            {
                                // Capturamos el SCOPE_IDENTITY() enviado por el SP
                                idRenovacion = Convert.ToInt32(cmdRenovacion.ExecuteScalar());
                                
                            }
                            else
                            {
                                idRenovacion = model.Renovacion.Id;
                                cmdRenovacion.ExecuteNonQuery();
                            }
                        }
    
                        // 3. Registrar Detalles
                        foreach (var det in model.Detalles)
                        {
                            using (var cmdDet = new SqlCommand("sp_CRUD_SolicitudDet", conexion, transaccion))
                            {
                                cmdDet.CommandType = CommandType.StoredProcedure;
                                if (det.Id > 0)
                                {
                                    cmdDet.Parameters.AddWithValue("Opcion", "UPDATE_BY_RENOVACION");
                                    cmdDet.Parameters.AddWithValue("Id", det.Id); // ID vinculado
                                }
                                else
                                {
                                    cmdDet.Parameters.AddWithValue("Opcion", "CREATE");
                                    det.IdRenovacion = idRenovacion;
                                }
                                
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

                        // 4. Actualizar Estado de la Cuota
                        using (var cmdDet = new SqlCommand("sp_CRUD_Cobro", conexion, transaccion))
                        {
                            cmdDet.CommandType = CommandType.StoredProcedure;
                            cmdDet.Parameters.AddWithValue("Opcion", "UPDATE_ESTADO_CUOTA");
                            cmdDet.Parameters.AddWithValue("IdSolicitudDet", 0);
                            cmdDet.Parameters.AddWithValue("IdSolicitudCab", idCabeceraGenerado); // Se corrigió el espacio en blanco al final
                            cmdDet.ExecuteNonQuery();
                        }

                        // 5. Actualizar Estado del Prestamo
                        using (var cmdCab = new SqlCommand("sp_CRUD_Cobro", conexion, transaccion))
                        {
                            cmdCab.CommandType = CommandType.StoredProcedure;
                            cmdCab.Parameters.AddWithValue("Opcion", "UPDATE_ESTADO_PRESTAMO");
                            cmdCab.Parameters.AddWithValue("IdSolicitudCab", idCabeceraGenerado); // Se corrigió el espacio en blanco al final
                            cmdCab.ExecuteNonQuery();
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
