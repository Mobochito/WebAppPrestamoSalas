using System;
using System.Collections.Generic;

namespace WebApiPrestamoSalas.Models;

public partial class TblProcedenciaCapital
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public DateTime FechaRegistro { get; set; }

    public DateTime FechaModificacion { get; set; }

    public virtual ICollection<TblSolicitudcab> TblSolicitudcabs { get; set; } = new List<TblSolicitudcab>();
}
