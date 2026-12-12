using System.ComponentModel.DataAnnotations;

namespace WebAppPrestamoSalas.Models
{
    public class CobroViewModel
    {
        public int IdSolicitudDet { get; set; }

        public int IdSolicitudCab { get; set; }

        [Display(Name = "Nº Préstamo")]
        public int NumeroPrestamo { get; set; }

        [Display(Name = "Fecha Préstamo")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaPrestamo { get; set; }

        [Display(Name = "Prestatario")]
        public string Prestatario { get; set; } = string.Empty;

        [Display(Name = "Monto Préstamo")]
        public decimal MontoPrestamo { get; set; }

        [Display(Name = "Plazo Préstamo")]
        public int PlazoPrestamo { get; set; }

        [Display(Name = "Tipo Plazo")]
        public string TipoPlazoPrestamo { get; set; } = string.Empty;

        [Display(Name = "Porcentaje interés")]
        public decimal PorcentajeInteres { get; set; }

        [Display(Name = "Estado")]
        public string Estado { get; set; } = string.Empty;

        [Display(Name = "Fecha Cobro Cuota")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaCobroCuota { get; set; }

        [Display(Name = "Cuota Préstamo")]
        public string CuotaPrestamo { get; set; } = string.Empty;

        [Display(Name = "Monto por Cobrar")]
        [DataType(DataType.Currency)]
        public decimal MontoPorCobrar { get; set; }

        [Display(Name = "Días por Mora")]
        public int DiasPorMora { get; set; }

        [Display(Name = "Monto por Mora")]
        [DataType(DataType.Currency)]
        public decimal MontoPorMora { get; set; }

        public bool AplicarMora { get; set; } = true;

        [Display(Name = "Fecha Cobro")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaCobro{ get; set; }

        [Display(Name = "Monto Cobrado")]
        [Required(ErrorMessage = "El campo es obligatorio...")]
        [DataType(DataType.Currency)]
        public decimal MontoCobro { get; set; }

        [Display(Name = "Saldo")]
        [DataType(DataType.Currency)]
        public decimal Saldo { get; set; }

        [Display(Name = "Observación")]
        [Required(ErrorMessage = "El campo es obligatorio...")]
        public string Observacion { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; }


        // NUEVAS PROPIEDADES PARA JAVASCRIPT (con formato Invariant)
        public string MontoPorCobrarJS => MontoPorCobrar.ToString(System.Globalization.CultureInfo.InvariantCulture);
        public string MontoPorMoraJS => MontoPorMora.ToString(System.Globalization.CultureInfo.InvariantCulture);
        public string MontoCobroJS => MontoCobro.ToString(System.Globalization.CultureInfo.InvariantCulture);

        public string TotalExigibleJS => (MontoPorCobrar + MontoPorMora).ToString(System.Globalization.CultureInfo.InvariantCulture);
    }
}
