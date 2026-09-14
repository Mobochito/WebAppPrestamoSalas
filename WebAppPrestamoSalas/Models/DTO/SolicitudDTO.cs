using System.ComponentModel.DataAnnotations;

namespace WebAppPrestamoSalas.Models.DTO
{
    public class SolicitudDetDTO
    {
        public DateTime Fecha { get; set; }

        [DataType(DataType.Currency)]
        public decimal Monto { get; set; }

        public bool bstPagado { get; set; } = false;

        public int IdEstado { get; set; }

        public string Observacion { get; set; } = string.Empty;
    }

    public class SolicitudDTO
    {
        public int IdPersona { get; set; }

        [DataType(DataType.Currency)]
        public decimal Monto { get; set; }

        public int Plazo { get; set; }

        public int IdTipoPlazo { get; set; }

        [DataType(DataType.Currency)]
        public decimal PorcentajeInteres { get; set; }

        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string Observacion { get; set; } = string.Empty;

        // Estado inicial: se debe pasar el id correspondiente a "ACTIVO" desde el controlador (ViewBag.IdEstadoActivo)
        public int IdEstado { get; set; }

        public List<SolicitudDetDTO> Detalles { get; set; } = new List<SolicitudDetDTO>();
    }
}
