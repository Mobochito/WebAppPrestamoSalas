namespace WebAppPrestamoSalas.Models
{
    public class SolicitudViewModel
    {
        public SolicitudCabModel Cabecera { get; set; } = new SolicitudCabModel();
        public List<SolicitudDetModel> Detalles { get; set; } = new List<SolicitudDetModel>();
    }
}
