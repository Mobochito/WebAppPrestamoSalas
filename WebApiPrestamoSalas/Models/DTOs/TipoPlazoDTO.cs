namespace WebApiPrestamoSalas.Models.DTOs
{
    public class TipoPlazoDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;

        public int CantidadDias { get; set; }

        public DateTime FechaRegistro { get; set; }

        public DateTime FechaModificacion { get; set; }
    }
}
