using System.ComponentModel.DataAnnotations;

namespace WebAppPrestamoSalas.Models
{
    public class ListaCobroViewModel
    {
        public int IdSolicitudDet { get; set; }

        public int IdSolicitudCab { get; set; }

        [Display(Name = "Fecha")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Fecha { get; set; }

        [Display(Name = "Prestatario")]
        public string Prestatario { get; set; } = string.Empty;

        [Display(Name = "Datos del Préstamo")]
        public string DatosPrestamo { get; set; } = string.Empty;

        [Display(Name = "Cuota")]
        public string CuotaPrestamo { get; set; } = string.Empty;

        [Display(Name = "Monto Cuota")]
        [DataType(DataType.Currency)]
        public decimal MontoCuota { get; set; }

        public int DiasPorMora { get; set; }

        [Display(Name = "Monto Por Mora")]
        [DataType(DataType.Currency)]
        public decimal MontoPorMora { get; set; }

        [Display(Name = "Monto Por Cobrar")]
        [DataType(DataType.Currency)]
        public decimal MontoPorCobrar { get; set; }

        [Display(Name = "Estado")]
        public string Estado { get; set; } = string.Empty;

        public bool bstLiquidar { get; set; }

        public string Observacion { get; set; } = string.Empty;

        [Display(Name = "Fecha Préstamo")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaPrestamo { get; set; }
        public bool bstSeleccion { get; set; }
    }
}
