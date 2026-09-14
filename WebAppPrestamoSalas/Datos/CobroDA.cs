using System.Data;
using System.Data.SqlClient;
using WebAppPrestamoSalas.Models;

namespace WebAppPrestamoSalas.Datos
{
    public class CobroDA
    {
        string procedimiento = "sp_CRUD_Cobro";

        public List<CobroModel> Listar()
        {
            var oLista = new List<CobroModel>();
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
                        oLista.Add(new CobroModel()
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            IdSolicitudDet = Convert.ToInt32(dr["IdSolicitudDet"]),
                            IdSolicitudCab = Convert.ToInt32(dr["IdSolicitudCab"]),
                            Monto = Convert.ToDecimal(dr["Monto"]),
                            Fecha = Convert.ToDateTime(dr["Fecha"]),
                            Observacion = dr["Observación"].ToString(),
                            FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
                        });
                    }
                }
            }
            return oLista;
        }

        public List<ListaCobroViewModel> ListarPorCobrar(DateTime fechaCorte)
        {
            var oLista = new List<ListaCobroViewModel>();
            var cn = new Conexion();

            using (var conexion = new SqlConnection(cn.getCadenaSQL()))
            {
                conexion.Open();
                SqlCommand cmd = new SqlCommand(procedimiento, conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                // Se envía una opción específica al procedimiento para traer solo los pendientes
                cmd.Parameters.AddWithValue("Opcion", "READ_POR_COBRAR");
                cmd.Parameters.AddWithValue("FechaCorte", fechaCorte);

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        oLista.Add(new ListaCobroViewModel()
                        {
                            IdSolicitudDet = Convert.ToInt32(dr["IdSolicitudDet"]),
                            IdSolicitudCab = Convert.ToInt32(dr["IdSolicitudCab"]),
                            Fecha = Convert.ToDateTime(dr["Fecha"]),
                            Prestatario = dr["Prestatario"].ToString(),
                            DatosPrestamo = dr["DatosPrestamo"].ToString(),
                            CuotaPrestamo = dr["CuotaPrestamo"].ToString(),
                            MontoCuota = Convert.ToDecimal(dr["MontoCuota"]),
                            DiasPorMora = Convert.ToInt32(dr["DiasPorMora"]),
                            MontoPorMora = Convert.ToDecimal(dr["MontoPorMora"]),
                            MontoPorCobrar = Convert.ToDecimal(dr["MontoPorCobrar"]),
                            Estado = dr["Estado"].ToString(),
                            bstLiquidar = Convert.ToBoolean(dr["bstLiquidar"]),
                            Observacion = dr["Observacion"].ToString(),
                            FechaPrestamo = Convert.ToDateTime(dr["FechaPrestamo"]),
                            bstSeleccion = Convert.ToBoolean(dr["bstLiquidar"])
                        });
                    }
                }
            }
            return oLista;
        }

        public CobroModel Obtener(int Id)
        {
            var oObjeto = new CobroModel();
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
                        oObjeto.IdSolicitudDet = Convert.ToInt32(dr["IdSolicitudDet"]);
                        oObjeto.IdSolicitudCab = Convert.ToInt32(dr["IdSolicitudCab"]);
                        oObjeto.Monto = Convert.ToDecimal(dr["Monto"]);
                        oObjeto.Fecha = Convert.ToDateTime(dr["Fecha"]);
                        oObjeto.Observacion = dr["Observación"].ToString();
                        oObjeto.FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]);
                    }
                }
            }
            return oObjeto;
        }

        public CobroViewModel ObtenerCuota(int Id)
        {
            var oObjeto = new CobroViewModel();
            var cn = new Conexion();
            using (var conexion = new SqlConnection(cn.getCadenaSQL()))
            {
                conexion.Open();
                SqlCommand cmd = new SqlCommand(procedimiento, conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("Opcion", "FIND_POR_COBRAR");
                cmd.Parameters.AddWithValue("IdSolicitudDet", Id);
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        oObjeto.IdSolicitudDet = Convert.ToInt32(dr["IdSolicitudDet"]);
                        oObjeto.IdSolicitudCab = Convert.ToInt32(dr["IdSolicitudCab"]);
                        oObjeto.NumeroPrestamo = Convert.ToInt32(dr["NumeroPrestamo"]);
                        oObjeto.FechaPrestamo = Convert.ToDateTime(dr["FechaPrestamo"]);
                        oObjeto.FechaCobroCuota = Convert.ToDateTime(dr["FechaCobroCuota"]);
                        oObjeto.Prestatario = dr["Prestatario"].ToString();
                        oObjeto.MontoPrestamo = Convert.ToDecimal(dr["MontoPrestamo"]);
                        oObjeto.PlazoPrestamo = Convert.ToInt32(dr["PlazoPrestamo"]);
                        oObjeto.TipoPlazoPrestamo = dr["TipoPlazoPrestamo"].ToString();
                        oObjeto.PorcentajeInteres = Convert.ToDecimal(dr["PorcentajeInteres"]);
                        oObjeto.Estado = dr["Estado"].ToString();
                        oObjeto.CuotaPrestamo = dr["CuotaPrestamo"].ToString();
                        oObjeto.MontoPorCobrar = Convert.ToDecimal(dr["MontoPorCobrar"]);
                        oObjeto.DiasPorMora = Convert.ToInt32(dr["DiasPorMora"]);
                        oObjeto.MontoPorMora = Convert.ToDecimal(dr["MontoPorMora"]);
                        oObjeto.FechaCobro = Convert.ToDateTime(dr["FechaCobro"]);
                        oObjeto.MontoCobro = Convert.ToDecimal(dr["MontoCobro"]);
                        oObjeto.Saldo = Convert.ToDecimal(dr["Saldo"]);
                        oObjeto.Observacion = dr["Observacion"].ToString();
                        oObjeto.FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]);
                    }
                }
            }
            return oObjeto;
        }




        //public CobroViewModel ObtenerCuota(int Id)
        //{
        //    var oObjeto = new CobroViewModel();
        //    var cn = new Conexion();

        //    using (var conexion = new SqlConnection(cn.getCadenaSQL()))
        //    {
        //        conexion.Open();

        //        using (SqlCommand cmd = new SqlCommand(procedimiento, conexion))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("Opcion", "FIND_POR_COBRAR");
        //            cmd.Parameters.AddWithValue("IdSolicitudDet", Id);

        //            using (var dr = cmd.ExecuteReader())
        //            {
        //                if (dr.Read())
        //                {
        //                    oObjeto.IdSolicitudDet = Convert.ToInt32(dr["IdSolicitudDet"]);
        //                    oObjeto.IdSolicitudCab = Convert.ToInt32(dr["IdSolicitudCab"]);
        //                    oObjeto.NumeroPrestamo = Convert.ToInt32(dr["NumeroPrestamo"]);
        //                    oObjeto.FechaPrestamo = Convert.ToDateTime(dr["FechaPrestamo"]);
        //                    oObjeto.FechaCobroCuota = Convert.ToDateTime(dr["FechaCobroCuota"]);
        //                    oObjeto.Prestatario = dr["Prestatario"]?.ToString() ?? string.Empty;
        //                    oObjeto.MontoPrestamo = Convert.ToDecimal(dr["MontoPrestamo"]);
        //                    oObjeto.PlazoPrestamo = Convert.ToInt32(dr["PlazoPrestamo"]);
        //                    oObjeto.TipoPlazoPrestamo = dr["TipoPlazoPrestamo"]?.ToString() ?? string.Empty;
        //                    oObjeto.PorcentajeInteres = Convert.ToDecimal(dr["PorcentajeInteres"]);
        //                    oObjeto.Estado = dr["Estado"]?.ToString() ?? string.Empty;
        //                    oObjeto.CuotaPrestamo = dr["CuotaPrestamo"]?.ToString() ?? string.Empty;
        //                    oObjeto.MontoPorCobrar = Convert.ToDecimal(dr["MontoPorCobrar"]);
        //                    oObjeto.DiasPorMora = Convert.ToInt32(dr["DiasPorMora"]);
        //                    oObjeto.MontoPorMora = Convert.ToDecimal(dr["MontoPorMora"]);

        //                    // Manejar posibles valores nulos en fechas
        //                    oObjeto.FechaCobro = dr["FechaCobro"] != DBNull.Value
        //                        ? Convert.ToDateTime(dr["FechaCobro"])
        //                        : DateTime.Now;

        //                    oObjeto.MontoCobro = dr["MontoCobro"] != DBNull.Value
        //                        ? Convert.ToDecimal(dr["MontoCobro"])
        //                        : 0;

        //                    oObjeto.Saldo = dr["Saldo"] != DBNull.Value
        //                        ? Convert.ToDecimal(dr["Saldo"])
        //                        : 0;

        //                    oObjeto.Observacion = dr["Observacion"]?.ToString() ?? string.Empty;
        //                    oObjeto.FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]);
        //                }
        //            }
        //        }
        //    }
        //    return oObjeto;
        //}

        public bool Guardar(CobroModel objeto)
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
                    cmd.Parameters.AddWithValue("IdSolicitudDet", objeto.IdSolicitudDet);
                    cmd.Parameters.AddWithValue("IdSolicitudCab", objeto.IdSolicitudCab);
                    cmd.Parameters.AddWithValue("Monto", objeto.Monto);
                    cmd.Parameters.AddWithValue("Fecha", objeto.Fecha);
                    cmd.Parameters.AddWithValue("Observación", objeto.Observacion);
                    cmd.Parameters.AddWithValue("FechaRegistro", objeto.FechaRegistro);
                    cmd.Parameters.AddWithValue("MontoPorMora", objeto.MontoPorMora);
                    cmd.Parameters.AddWithValue("DiasPorMora", objeto.DiasPorMora);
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

        public bool Editar(CobroModel objeto)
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
                    cmd.Parameters.AddWithValue("IdSolicitudDet", objeto.IdSolicitudDet);
                    cmd.Parameters.AddWithValue("IdSolicitudCab", objeto.IdSolicitudCab);
                    cmd.Parameters.AddWithValue("Monto", objeto.Monto);
                    cmd.Parameters.AddWithValue("Fecha", objeto.Fecha);
                    cmd.Parameters.AddWithValue("Observación", objeto.Observacion);
                    cmd.Parameters.AddWithValue("FechaRegistro", objeto.FechaRegistro);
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


        public bool GuardarTransaccion(CobroModel objeto)
        {
            bool result = false;
            var cn = new Conexion();

            using (var conexion = new SqlConnection(cn.getCadenaSQL()))
            {
                conexion.Open();

                using (var transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        // 1. Registrar Cobro
                        int idCobro = 0;
                        using (var cmd = new SqlCommand(procedimiento, conexion, transaccion))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("Opcion", "CREATE");
                            cmd.Parameters.AddWithValue("IdSolicitudDet", objeto.IdSolicitudDet);
                            cmd.Parameters.AddWithValue("IdSolicitudCab", objeto.IdSolicitudCab);
                            cmd.Parameters.AddWithValue("Monto", objeto.Monto);
                            cmd.Parameters.AddWithValue("Fecha", objeto.Fecha);
                            cmd.Parameters.AddWithValue("Observación", (object)objeto.Observacion ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("FechaRegistro", objeto.FechaRegistro == DateTime.MinValue ? DateTime.Now : objeto.FechaRegistro);
                            cmd.Parameters.AddWithValue("MontoPorMora", objeto.MontoPorMora);
                            cmd.Parameters.AddWithValue("DiasPorMora", objeto.DiasPorMora);

                            // ExecuteScalar ejecuta el SP UNA SOLA VEZ y retorna el id generado (SCOPE_IDENTITY)
                            object scalarResult = cmd.ExecuteScalar();
                            if (scalarResult != null && scalarResult != DBNull.Value)
                            {
                                idCobro = Convert.ToInt32(scalarResult);
                            }
                        }

                        // 2. Actualizar Estado de la Cuota
                        using (var cmdDet = new SqlCommand(procedimiento, conexion, transaccion))
                        {
                            cmdDet.CommandType = CommandType.StoredProcedure;
                            cmdDet.Parameters.AddWithValue("Opcion", "UPDATE_ESTADO_CUOTA");
                            cmdDet.Parameters.AddWithValue("IdSolicitudDet", objeto.IdSolicitudDet);
                            cmdDet.Parameters.AddWithValue("IdSolicitudCab", objeto.IdSolicitudCab); // Se corrigió el espacio en blanco al final
                            cmdDet.ExecuteNonQuery();
                        }

                        // 3. Actualizar Estado del Prestamo
                        using (var cmdCab = new SqlCommand(procedimiento, conexion, transaccion))
                        {
                            cmdCab.CommandType = CommandType.StoredProcedure;
                            cmdCab.Parameters.AddWithValue("Opcion", "UPDATE_ESTADO_PRESTAMO");
                            cmdCab.Parameters.AddWithValue("IdSolicitudCab", objeto.IdSolicitudCab); // Se corrigió el espacio en blanco al final
                            cmdCab.ExecuteNonQuery();
                        }

                        // Confirmar la transacción
                        transaccion.Commit();
                        result = true;
                    }
                    catch (Exception)
                    {
                        // Revertir en caso de error
                        transaccion.Rollback();
                        result = false;
                    }
                }
            }

            return result;
        }
    }
}
