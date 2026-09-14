namespace WebAppPrestamoSalas.Models
{
    public class CobroModel
    {
        public int Id { get; set; }
        public int IdSolicitudDet { get; set; }
        public int IdSolicitudCab { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public string Observacion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }

        public decimal MontoPorMora { get; set; }
        public int DiasPorMora{ get; set; }

        // Propiedades opcionales de lectura/navegación para mostrar en la interfaz
        public string? NumeroCuotaInfo { get; set; }
    }
}
