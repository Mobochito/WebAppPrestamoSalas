using WebAppPrestamoSalas.Datos;
using WebAppPrestamoSalas.Models;
using static WebAppPrestamoSalas.Models.DashboardViewModel;

namespace WebAppPrestamoSalas.Services
{
    public interface IDashboardService
    {
        DashboardViewModel GetDashboardData();
        KPIMetrics CalculateKPIs(List<PrestamoModel> prestamos);
        List<ChartData> GetEstadoDistribucion(List<PrestamoModel> prestamos);
        List<ChartData> GetRecuperacionMensual(List<PrestamoModel> prestamos);
        List<ChartData> GetCarteraVencida(List<PrestamoModel> prestamos);
        List<ChartData> GetProcedenciaCapital(List<PrestamoModel> prestamos);
    }

    public class DashboardService : IDashboardService
    {

        public DashboardViewModel GetDashboardData()
        {
            // Simular datos - en producción vendría de la base de datos
            var prestamos = GetMockPrestamos();

            return new DashboardViewModel
            {
                Prestamos = prestamos,
                KPIMetrics = CalculateKPIs(prestamos),
                EstadoDistribucion = GetEstadoDistribucion(prestamos),
                RecuperacionMensual = GetRecuperacionMensual(prestamos),
                CarteraVencida = GetCarteraVencida(prestamos),
                ProcedenciaCapital = GetProcedenciaCapital(prestamos)
            };

        }


        public KPIMetrics CalculateKPIs(List<PrestamoModel> prestamos)
        {
            var totalDesembolsado = prestamos.Sum(p => p.MontoDesembolsado);
            var totalCobrado = prestamos.Sum(p => p.MontoCobrado);
            var totalPorRecuperar = prestamos.Sum(p => p.MontoPorRecuperar);
            var totalActivos = prestamos.Count(p => p.Estado == "ACTIVO");
            var totalVencidos = prestamos.Count(p => p.EstadoPlazo == "Vencido");

            return new KPIMetrics
            {
                TotalDesembolsado = totalDesembolsado,
                TotalCobrado = totalCobrado,
                TotalPorRecuperar = totalPorRecuperar,
                PorcentajeRecuperacionGeneral = totalDesembolsado > 0 ? (totalCobrado / totalDesembolsado) * 100 : 0m,
                PorcentajeCarteraVencida = totalPorRecuperar > 0 ? (prestamos.Where(p => p.EstadoPlazo == "Vencido").Sum(p => p.MontoPorRecuperar) / totalPorRecuperar) * 100 : 0m,
                TotalPrestamosActivos = totalActivos,
                TotalPrestamosVencidos = totalVencidos,
                PromedioDiasVencidos = prestamos.Any(p => p.DiasVencidos > 0)
                    ? prestamos.Where(p => p.DiasVencidos > 0).Average(p => (decimal)p.DiasVencidos)
                    : 0m,
                EfectividadCobranza = totalCobrado > 0 ? (totalCobrado / (totalCobrado + totalPorRecuperar)) * 100 : 0m,
                RiesgoCartera = totalDesembolsado > 0 ? (totalPorRecuperar / totalDesembolsado) * 100 : 0m,
                TotalPrestamos = prestamos.Count
            };

        }

        public List<ChartData> GetCarteraVencida(List<PrestamoModel> prestamos)
        {
            var rangos = new[]
            {
                new { Label = "0-30 días", Min = 0, Max = 30 },
                new { Label = "31-60 días", Min = 31, Max = 60 },
                new { Label = "61-90 días", Min = 61, Max = 90 },
                new { Label = "90+ días", Min = 91, Max = int.MaxValue }
            };

            var colors = new[] { "#4CAF50", "#FFC107", "#FF9800", "#f44336" };

            return rangos.Select((rango, index) => new ChartData
            {
                Label = rango.Label,
                Value = prestamos
                    .Where(p => p.DiasVencidos >= rango.Min && p.DiasVencidos <= rango.Max)
                    .Sum(p => p.MontoPorRecuperar),
                Color = colors[index % colors.Length]
            }).ToList();

        }


        public List<ChartData> GetEstadoDistribucion(List<PrestamoModel> prestamos)
        {
            var colors = new[] { "#4CAF50", "#FFC107", "#f44336" };
            var estados = new[] { "ACTIVO", "PAGADO", "MOROSO" };

            return estados.Select((estado, index) => new ChartData
            {
                Label = estado,
                Value = prestamos.Count(p => p.Estado == estado),
                Color = colors[index % colors.Length]
            }).ToList();

        }

        public List<ChartData> GetProcedenciaCapital(List<PrestamoModel> prestamos)
        {
            var colors = new[] { "#9C27B0", "#3F51B5", "#009688", "#FF5722" };

            return prestamos
                .GroupBy(p => p.ProcedenciaCapital)
                .Select((g, index) => new ChartData
                {
                    Label = g.Key,
                    Value = g.Sum(p => p.MontoDesembolsado),
                    Color = colors[index % colors.Length]
                })
                .ToList();

        }

        public List<ChartData> GetRecuperacionMensual(List<PrestamoModel> prestamos)
        {
            // Agrupar por mes de solicitud
            return prestamos
                .GroupBy(p => new { p.FechaSolicitud.Year, p.FechaSolicitud.Month })
                .Select(g => new ChartData
                {
                    Label = $"{g.Key.Month}/{g.Key.Year}",
                    Value = g.Sum(p => p.MontoCobrado),
                    Color = "#2196F3"
                })
                .OrderBy(c => c.Label)
                .ToList();

        }


        private List<PrestamoModel> GetMockPrestamos()
        {
            DashboardDA _datos = new DashboardDA();
            var oLista = _datos.ObtenerPrestamos();
            return oLista;
            //return new List<PrestamoModel>
            //{
            //    new PrestamoModel
            //    {
            //        IdSolicitud = 29,
            //        FechaSolicitud = new DateTime(2026, 6, 15),
            //        NombrePersona = "KENNETH",
            //        MontoDesembolsado = 120.00m,
            //        MontoCobrado = 40.26m,
            //        MontoPorRecuperar = 79.74m,
            //        Plazo = 4,
            //        TipoPlazo = "MENSUAL",
            //        DiasVencidos = 59,
            //        PorcentajeRecuperacion = 33.55m,
            //        PorcentajePorRecuperar = 66.45m,
            //        Estado = "ACTIVO",
            //        ProcedenciaCapital = "BG BARBARA – AHORRO",
            //        PorcentajeInteres = 15.00m,
            //        EstadoPlazo = "Vencido"
            //    }
               
            //};
        }

    }
}
