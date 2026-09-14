using System.ComponentModel.DataAnnotations;

namespace WebAppPrestamoSalas.Models
{
      public class SolicitudDetTargetViewModel
    {
        public int Id { get; set; }
        public int IdSolicitudCab { get; set; }

        [Display(Name = "Línea")]
        public int Linea { get; set; }

        [Display(Name = "Fecha")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Fecha { get; set; }

        [Display(Name = "Capital")]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "C2")]
        public decimal Capital { get; set; }

        [Display(Name = "Interés")]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "C2")]
        public decimal Interes { get; set; }

        [Display(Name = "Monto")]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "C2")]
        public decimal Monto { get; set; }

        [Display(Name = "Estado")]
        public string Estado { get; set; }

        [Display(Name = "Observación")]
        public string Observacion { get; set; }

        [Display(Name = "ID Renovación")]
        public int? IdRenovacion { get; set; }

        [Display(Name = "Fecha Renovación")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FechaRenovacion { get; set; }

        // Propiedades adicionales para cálculos
        public bool EstaPagada => Estado?.ToUpper() == "PAGADO";
        public bool EstaPendiente => Estado?.ToUpper() == "PENDIENTE";
        public bool EstaVencida => Fecha < DateTime.Now && Estado?.ToUpper() != "PAGADO";
        public bool FueRenovada => IdRenovacion.HasValue && IdRenovacion.Value > 0;

        public string EstadoConColor => Estado?.ToUpper() switch
        {
            "PAGADO" => "✅ PAGADO",
            "PENDIENTE" => "⏳ PENDIENTE",
            "VENCIDO" => "❌ VENCIDO",
            "ANULADO" => "⛔ ANULADO",
            _ => Estado ?? "SIN ESTADO"
        };

        public string EstadoBadgeClass => Estado?.ToUpper() switch
        {
            "PAGADO" => "badge bg-success",
            "PENDIENTE" => "badge bg-warning",
            "VENCIDO" => "badge bg-danger",
            "ANULADO" => "badge bg-secondary",
            _ => "badge bg-light"
        };
    }
}
