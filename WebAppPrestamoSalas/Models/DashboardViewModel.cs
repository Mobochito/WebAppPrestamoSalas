namespace WebAppPrestamoSalas.Models
{
    public class DashboardViewModel
    {
        public List<PrestamoModel> Prestamos { get; set; }
        public KPIMetrics KPIMetrics { get; set; }
        public List<ChartData> EstadoDistribucion { get; set; }
        public List<ChartData> RecuperacionMensual { get; set; }
        public List<ChartData> CarteraVencida { get; set; }
        public List<ChartData> ProcedenciaCapital { get; set; }
    }

    public class KPIMetrics
    {
        public int TotalPrestamos { get; set; }
        public decimal TotalDesembolsado { get; set; }
        public decimal TotalActivos { get; set; }
        public decimal TotalPagados { get; set; }
        public decimal TotalPorRecuperar { get; set; }
        public decimal TotalCobrado { get; set; }
        public decimal PromedioDiasVencidos { get; set; }
        public int TotalVencidos { get; set; }
        public decimal TotalMora { get; set; }
        public decimal PorcentajeRecuperacionGeneral { get; set; }
        public decimal PorcentajeCarteraVencida { get; set; }
        public decimal RiesgoCartera { get; set; }
        public decimal EfectividadCobranza { get; set; }
        public int TotalPrestamosActivos { get; set; }
        public int TotalPrestamosVencidos { get; set; }
    }

    public class ChartData
    {
        public string Label { get; set; }
        public decimal Value { get; set; }
        public string Color { get; set; }
    }

    // Modelo para Cobros por Solicitud
    public class CobrosPorSolicitudModel
    {
        public int IdSolicitud { get; set; }
        public string NombrePersona { get; set; }
        public decimal MontoTotal { get; set; }
        public int NumeroCobros { get; set; }
        public decimal TotalCobrado { get; set; }
        public decimal TotalMora { get; set; }
        public decimal PromedioDiasMora { get; set; }
    }
}
