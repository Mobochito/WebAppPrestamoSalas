using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppPrestamoSalas.Models
{
    [Table("tblSolicitudcab")]
    public class SolicitudCabModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdPersona { get; set; }

        [Required]
        [Column(TypeName = "numeric(9,2)")]
        public decimal Monto { get; set; }

        [Required]
        public int Plazo { get; set; }

        [Required]
        public int IdTipoPlazo { get; set; }

        [Required]
        [Column(TypeName = "numeric(6,2)")]
        public decimal PorcentajeInteres { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        [StringLength(500)]
        public string Observación { get; set; } = string.Empty;

        [Required]
        public int IdEstado { get; set; }

        [Required]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Required]
        public DateTime FechaModificacion { get; set; } = DateTime.Now;

        [Required]
        public int IdProcedenciaCapital { get; set; }

        // Relaciones (Propiedades de Navegación)
        [ForeignKey("IdPersona")]
        public virtual PersonaModel? Persona { get; set; }

        [ForeignKey("IdTipoPlazo")]
        public virtual TipoPlazoModel? TipoPlazo { get; set; }

        [ForeignKey("IdEstado")]
        public virtual EstadoModel? Estado { get; set; }

        [ForeignKey("IdProcedenciaCapital")]
        public virtual ProcedenciaCapitalModel? ProcedenciaCapital { get; set; }

        public virtual ICollection<SolicitudDetModel> Detalles { get; set; } = new List<SolicitudDetModel>();
        public virtual ICollection<RenovacionModel> Renovaciones { get; set; } = new List<RenovacionModel>();
    }
}
