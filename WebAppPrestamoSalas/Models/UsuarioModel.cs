using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppPrestamoSalas.Models
{
    [Table("tblUsuario")]
    public class UsuarioModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage ="El campo Usuario es obligatorio...")]
        [StringLength(50)]
        public string Usuario { get; set; } = string.Empty; // Mapeado a la columna 'Usuario'

        [Required(ErrorMessage = "El campo Email es obligatorio...")]
        [EmailAddress]
        [StringLength(50)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo Contraseña es obligatorio...")]
        [StringLength(20)]
        public string Contrasenia { get; set; } = string.Empty;

        [Required]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Required]
        public DateTime FechaModificacion { get; set; } = DateTime.Now;
    }
}
