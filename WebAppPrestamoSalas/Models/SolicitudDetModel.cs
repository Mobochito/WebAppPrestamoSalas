using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppPrestamoSalas.Models
{
    [Table("tblSolicitudDet")]
    public class SolicitudDetModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdSolicitudCab { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        [Column(TypeName = "numeric(9,2)")]
        public decimal Capital { get; set; }

        [Required]
        [Column(TypeName = "numeric(9,2)")]
        public decimal Interes { get; set; }

        [Required]
        [Column(TypeName = "numeric(9,2)")]
        public decimal Monto { get; set; }

        [Required]
        public bool bstPagado { get; set; } // BIT mapea a bool

        [Required]
        public int IdEstado { get; set; }

        [Required]
        [StringLength(500)]
        public string Observacion { get; set; } = string.Empty;

        [Required]
        public int IdRenovacion { get; set; }

        [Required]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Required]
        public DateTime FechaModificacion { get; set; } = DateTime.Now;

        // Relaciones
        [ForeignKey("IdSolicitudCab")]
        public virtual SolicitudCabModel? SolicitudCab { get; set; }

        [ForeignKey("IdEstado")]
        public virtual EstadoModel? Estado { get; set; }
    }
}
