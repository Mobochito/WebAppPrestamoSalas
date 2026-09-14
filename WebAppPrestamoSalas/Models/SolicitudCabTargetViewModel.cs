using System.ComponentModel.DataAnnotations;

namespace WebAppPrestamoSalas.Models
{
    public class SolicitudCabTargetViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Fecha")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Fecha { get; set; }

        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [Display(Name = "Monto")]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "C2")]
        public decimal Monto { get; set; }

        [Display(Name = "Plazo")]
        public int Plazo { get; set; }

        [Display(Name = "Tipo de Plazo")]
        public string TipoPlazo { get; set; }

        [Display(Name = "Interés")]
        [DisplayFormat(DataFormatString = "{0:F2}%")]
        public decimal PorcentajeInteres { get; set; }

        [Display(Name = "Estado")]
        public string Estado { get; set; }

        [Display(Name = "Procedencia del Capital")]
        public string ProcedenciaCapital { get; set; }

        [Display(Name = "Observación")]
        public string Observación { get; set; }

        // Propiedades adicionales para cálculos
        public decimal MontoConInteres => Monto + (Monto * (PorcentajeInteres / 100));

        public DateTime FechaVencimiento => Fecha.AddMonths(Plazo);

        public string EstadoConColor => Estado switch
        {
            "ACTIVO" => "✅ ACTIVO",
            "PAGADO" => "✅ PAGADO",
            "VENCIDO" => "❌ VENCIDO",
            "ANULADO" => "⛔ ANULADO",
            _ => Estado
        };
    }
}
