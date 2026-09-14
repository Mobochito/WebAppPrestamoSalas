namespace WebAppPrestamoSalas.Models
{
    public class SolicitudTargetViewModel
    {
        public SolicitudCabTargetViewModel Cabecera { get; set; } = new SolicitudCabTargetViewModel();
        public List<SolicitudDetTargetViewModel> Detalles { get; set; } = new List<SolicitudDetTargetViewModel>();

        public SolicitudTargetViewModel()
        {
            Cabecera = new SolicitudCabTargetViewModel();
            Detalles = new List<SolicitudDetTargetViewModel>();
        }
    }
}
