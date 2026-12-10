using System;
using System.Collections.Generic;

namespace WebApiPrestamoSalas.Models;

public partial class TblEstado
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public bool BstAplicaParaCabecera { get; set; }

    public DateTime FechaRegistro { get; set; }

    public DateTime FechaModificacion { get; set; }

    public virtual ICollection<TblSolicitudDet> TblSolicitudDets { get; set; } = new List<TblSolicitudDet>();

    public virtual ICollection<TblSolicitudcab> TblSolicitudcabs { get; set; } = new List<TblSolicitudcab>();
}
