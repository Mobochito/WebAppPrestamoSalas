using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppPrestamoSalas.Models
{
    public class ListaRenovacionViewModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime FechaSolicitud { get; set; }

        [Required]
        public DateTime FechaRenovacion { get; set; }

        [Required]
        public required string Nombre { get; set; }

        [Required]
        [Column(TypeName = "numeric(9,2)")]
        public decimal Monto { get; set; }
        [Required]
        public int Plazo { get; set; }

        [Required]
        public required string TipoPlazo { get; set; }

        [Required]
        [Column(TypeName = "numeric(6,2)")]
        public decimal PorcentajeInteres { get; set; }

        [Required]
        public required string Estado { get; set; }

        [Required]
        public required string ProcedenciaCapital { get; set; }
    }
}
