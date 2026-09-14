// Datos/DashboardDA.cs
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WebAppPrestamoSalas.Models;

namespace WebAppPrestamoSalas.Datos
{
    public class DashboardDA
    {
        private readonly Conexion _conexion;
        private const string PROCEDIMIENTO = "sp_Dashboard_GetData";

        public DashboardDA()
        {
            _conexion = new Conexion();
        }

        /// <summary>
        /// Obtiene todos los préstamos para el dashboard
        /// </summary>
        public List<PrestamoModel> ObtenerPrestamos()
        {
            var lista = new List<PrestamoModel>();

            using (var conexion = new SqlConnection(_conexion.getCadenaSQL()))
            {
                conexion.Open();

                using (var cmd = new SqlCommand(PROCEDIMIENTO, conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Opcion", "PRESTAMOS");

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new PrestamoModel()
                            {
                                IdSolicitud = Convert.ToInt32(dr["IdSolicitud"]),
                                FechaSolicitud = Convert.ToDateTime(dr["FechaSolicitud"]),
                                NombrePersona = dr["NombrePersona"].ToString(),
                                MontoDesembolsado = Convert.ToDecimal(dr["MontoDesembolsado"]),
                                MontoCobrado = Convert.ToDecimal(dr["MontoCobrado"]),
                                MontoPorRecuperar = Convert.ToDecimal(dr["MontoPorRecuperar"]),
                                Plazo = Convert.ToInt32(dr["Plazo"]),
                                TipoPlazo = dr["TipoPlazo"].ToString(),
                                DiasVencidos = dr["DiasVencidos"] != DBNull.Value ? Convert.ToInt32(dr["DiasVencidos"]) : 0,
                                PorcentajeRecuperacion = Convert.ToDecimal(dr["PorcentajeRecuperacion"]),
                                PorcentajePorRecuperar = Convert.ToDecimal(dr["PorcentajePorRecuperar"]),
                                Estado = dr["Estado"].ToString(),
                                ProcedenciaCapital = dr["ProcedenciaCapital"].ToString(),
                                PorcentajeInteres = Convert.ToDecimal(dr["PorcentajeInteres"]),
                                EstadoPlazo = dr["EstadoPlazo"].ToString()
                                //FechaVencimiento = dr["FechaVencimiento"] != DBNull.Value ? Convert.ToDateTime(dr["FechaVencimiento"]) : DateTime.Now,
                                //TotalMora = dr["TotalMora"] != DBNull.Value ? Convert.ToDecimal(dr["TotalMora"]) : 0
                            });
                        }
                    }
                }
            }

            return lista;
        }

        /// <summary>
        /// Obtiene los KPIs del dashboard
        /// </summary>
        public KPIMetrics ObtenerKPIs()
        {
            var metrics = new KPIMetrics();

            using (var conexion = new SqlConnection(_conexion.getCadenaSQL()))
            {
                conexion.Open();

                using (var cmd = new SqlCommand(PROCEDIMIENTO, conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Opcion", "KPIS");

                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            metrics.TotalPrestamos = Convert.ToInt32(dr["TotalPrestamos"]);
                            metrics.TotalDesembolsado = Convert.ToDecimal(dr["TotalDesembolsado"]);
                            metrics.TotalActivos = Convert.ToDecimal(dr["TotalActivos"]);
                            metrics.TotalPagados = Convert.ToDecimal(dr["TotalPagados"]);
                            metrics.TotalPorRecuperar = Convert.ToDecimal(dr["TotalPorRecuperar"]);
                            metrics.TotalCobrado = Convert.ToDecimal(dr["TotalCobrado"]);
                            metrics.PromedioDiasVencidos = dr["PromedioDiasVencidos"] != DBNull.Value ? Convert.ToDecimal(dr["PromedioDiasVencidos"]) : 0;
                            metrics.TotalVencidos = Convert.ToInt32(dr["TotalVencidos"]);
                            metrics.TotalMora = dr["TotalMora"] != DBNull.Value ? Convert.ToDecimal(dr["TotalMora"]) : 0;

                            // Calcular indicadores adicionales
                            metrics.TotalPrestamosActivos = Convert.ToInt32(metrics.TotalActivos);
                            metrics.TotalPrestamosVencidos = metrics.TotalVencidos;

                            // Porcentaje de recuperación general
                            metrics.PorcentajeRecuperacionGeneral = metrics.TotalDesembolsado > 0 ?
                                (metrics.TotalCobrado / metrics.TotalDesembolsado) * 100 : 0;

                            // Porcentaje de cartera vencida
                            metrics.PorcentajeCarteraVencida = metrics.TotalDesembolsado > 0 ?
                                (metrics.TotalPorRecuperar / metrics.TotalDesembolsado) * 100 : 0;

                            // Riesgo de cartera
                            metrics.RiesgoCartera = metrics.TotalDesembolsado > 0 ?
                                (metrics.TotalPorRecuperar / metrics.TotalDesembolsado) * 100 : 0;

                            // Efectividad de cobranza
                            metrics.EfectividadCobranza = (metrics.TotalCobrado + metrics.TotalPorRecuperar) > 0 ?
                                (metrics.TotalCobrado / (metrics.TotalCobrado + metrics.TotalPorRecuperar)) * 100 : 0;
                        }
                    }
                }
            }

            return metrics;
        }

        /// <summary>
        /// Obtiene la distribución de estados de los préstamos
        /// </summary>
        public List<ChartData> ObtenerEstadoDistribucion()
        {
            var lista = new List<ChartData>();

            using (var conexion = new SqlConnection(_conexion.getCadenaSQL()))
            {
                conexion.Open();

                using (var cmd = new SqlCommand(PROCEDIMIENTO, conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Opcion", "ESTADO_DISTRIBUCION");

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new ChartData()
                            {
                                Label = dr["Label"].ToString(),
                                Value = Convert.ToDecimal(dr["Value"]),
                                Color = dr["Color"].ToString()
                            });
                        }
                    }
                }
            }

            return lista;
        }

        /// <summary>
        /// Obtiene la recuperación mensual de cobros
        /// </summary>
        public List<ChartData> ObtenerRecuperacionMensual()
        {
            var lista = new List<ChartData>();

            using (var conexion = new SqlConnection(_conexion.getCadenaSQL()))
            {
                conexion.Open();

                using (var cmd = new SqlCommand(PROCEDIMIENTO, conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Opcion", "RECUPERACION_MENSUAL");

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new ChartData()
                            {
                                Label = dr["Label"].ToString(),
                                Value = Convert.ToDecimal(dr["Value"]),
                                Color = dr["Color"].ToString()
                            });
                        }
                    }
                }
            }

            return lista;
        }

        /// <summary>
        /// Obtiene la cartera vencida por rangos de días
        /// </summary>
        public List<ChartData> ObtenerCarteraVencida()
        {
            var lista = new List<ChartData>();

            using (var conexion = new SqlConnection(_conexion.getCadenaSQL()))
            {
                conexion.Open();

                using (var cmd = new SqlCommand(PROCEDIMIENTO, conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Opcion", "CARTERA_VENCIDA");

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new ChartData()
                            {
                                Label = dr["Label"].ToString(),
                                Value = Convert.ToDecimal(dr["Value"]),
                                Color = dr["Color"].ToString()
                            });
                        }
                    }
                }
            }

            return lista;
        }

        /// <summary>
        /// Obtiene la procedencia del capital
        /// </summary>
        public List<ChartData> ObtenerProcedenciaCapital()
        {
            var lista = new List<ChartData>();

            using (var conexion = new SqlConnection(_conexion.getCadenaSQL()))
            {
                conexion.Open();

                using (var cmd = new SqlCommand(PROCEDIMIENTO, conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Opcion", "PROCEDENCIA_CAPITAL");

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new ChartData()
                            {
                                Label = dr["Label"].ToString(),
                                Value = Convert.ToDecimal(dr["Value"]),
                                Color = dr["Color"].ToString()
                            });
                        }
                    }
                }
            }

            return lista;
        }

        /// <summary>
        /// Obtiene el detalle de cobros por solicitud
        /// </summary>
        public List<CobrosPorSolicitudModel> ObtenerCobrosPorSolicitud()
        {
            var lista = new List<CobrosPorSolicitudModel>();

            using (var conexion = new SqlConnection(_conexion.getCadenaSQL()))
            {
                conexion.Open();

                using (var cmd = new SqlCommand(PROCEDIMIENTO, conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Opcion", "COBROS_POR_SOLICITUD");

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new CobrosPorSolicitudModel()
                            {
                                IdSolicitud = Convert.ToInt32(dr["IdSolicitud"]),
                                NombrePersona = dr["NombrePersona"].ToString(),
                                MontoTotal = Convert.ToDecimal(dr["MontoTotal"]),
                                NumeroCobros = Convert.ToInt32(dr["NumeroCobros"]),
                                TotalCobrado = Convert.ToDecimal(dr["TotalCobrado"]),
                                TotalMora = Convert.ToDecimal(dr["TotalMora"]),
                                PromedioDiasMora = dr["PromedioDiasMora"] != DBNull.Value ? Convert.ToDecimal(dr["PromedioDiasMora"]) : 0
                            });
                        }
                    }
                }
            }

            return lista;
        }

        /// <summary>
        /// Obtiene todos los datos del dashboard en una sola llamada
        /// </summary>
        public DashboardViewModel ObtenerDashboardCompleto()
        {
            var viewModel = new DashboardViewModel();

            // Obtener préstamos
            viewModel.Prestamos = ObtenerPrestamos();

            // Obtener KPIs
            viewModel.KPIMetrics = ObtenerKPIs();

            // Obtener datos para gráficos
            viewModel.EstadoDistribucion = ObtenerEstadoDistribucion();
            viewModel.RecuperacionMensual = ObtenerRecuperacionMensual();
            viewModel.CarteraVencida = ObtenerCarteraVencida();
            viewModel.ProcedenciaCapital = ObtenerProcedenciaCapital();

            return viewModel;
        }
    }
}
