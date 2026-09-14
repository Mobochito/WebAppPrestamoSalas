using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppPrestamoSalas.Models
{
    [Table("tblRenovacion")]
    public class RenovacionModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdSolicitudCab { get; set; }

        [Required]
        public int Plazo { get; set; }

        [Required]
        public int IdTipoPlazo { get; set; }

        [Required]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Required]
        public string Observacion { get; set; } = string.Empty;

        // Relaciones
        [ForeignKey("IdSolicitudCab")]
        public virtual SolicitudCabModel? SolicitudCab { get; set; }

        [ForeignKey("IdTipoPlazo")]
        public virtual TipoPlazoModel? TipoPlazo { get; set; }
    }
}
