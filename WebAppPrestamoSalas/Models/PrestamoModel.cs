using System.ComponentModel.DataAnnotations;

namespace WebAppPrestamoSalas.Models
{
    public class PrestamoModel
    {
        public int IdSolicitud { get; set; }

        [Display(Name = "Fecha Solicitud")]
        [DataType(DataType.Date)]
        public DateTime FechaSolicitud { get; set; }

        [Display(Name = "Cliente")]
        public string NombrePersona { get; set; }

        [Display(Name = "Monto Desembolsado")]
        [DataType(DataType.Currency)]
        public decimal MontoDesembolsado { get; set; }

        [Display(Name = "Monto Cobrado")]
        [DataType(DataType.Currency)]
        public decimal MontoCobrado { get; set; }

        [Display(Name = "Monto por Recuperar")]
        [DataType(DataType.Currency)]
        public decimal MontoPorRecuperar { get; set; }

        public int Plazo { get; set; }

        [Display(Name = "Tipo Plazo")]
        public string TipoPlazo { get; set; }

        [Display(Name = "Días Vencidos")]
        public int DiasVencidos { get; set; }

        [Display(Name = "% Recuperación")]
        [DisplayFormat(DataFormatString = "{0:P2}")]
        public decimal PorcentajeRecuperacion { get; set; }

        [Display(Name = "% por Recuperar")]
        [DisplayFormat(DataFormatString = "{0:P2}")]
        public decimal PorcentajePorRecuperar { get; set; }

        public string Estado { get; set; }

        [Display(Name = "Procedencia Capital")]
        public string ProcedenciaCapital { get; set; }

        [Display(Name = "% Interés")]
        public decimal PorcentajeInteres { get; set; }

        [Display(Name = "Estado Plazo")]
        public string EstadoPlazo { get; set; }

        //[Display(Name = "Fecha Vencimiento")]
        //public DateTime FechaVencimiento { get; set; }
        
        //[Display(Name = "Total Mora")]
        //public decimal TotalMora { get; set; }

    }
}
