namespace WebAppPrestamoSalas.Models
{
    public class RenovacionViewModel
    {
        public SolicitudCabModel Cabecera { get; set; } = new SolicitudCabModel();
        public List<SolicitudDetModel> Detalles { get; set; } = new List<SolicitudDetModel>();
        public RenovacionModel Renovacion { get; set; } = new RenovacionModel();

        public string Vista { get; set; } = string.Empty;
        public RenovacionViewModel()
        {
            Cabecera = new SolicitudCabModel();
            Detalles = new List<SolicitudDetModel>();
            Renovacion = new RenovacionModel(); 
        }
    }
}
