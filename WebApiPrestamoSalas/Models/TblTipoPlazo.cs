using System;
using System.Collections.Generic;

namespace WebApiPrestamoSalas.Models;

public partial class TblTipoPlazo
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public int CantidadDias { get; set; }

    public DateTime FechaRegistro { get; set; }

    public DateTime FechaModificacion { get; set; }

    public virtual ICollection<TblRenovacion> TblRenovacions { get; set; } = new List<TblRenovacion>();

    public virtual ICollection<TblSolicitudcab> TblSolicitudcabs { get; set; } = new List<TblSolicitudcab>();
}
