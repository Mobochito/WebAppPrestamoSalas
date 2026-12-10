using System;
using System.Collections.Generic;

namespace WebApiPrestamoSalas.Models;

public partial class TblSolicitudDet
{
    public int Id { get; set; }

    public int IdSolicitudCab { get; set; }

    public DateTime Fecha { get; set; }

    public decimal Monto { get; set; }

    public bool BstPagado { get; set; }

    public int IdEstado { get; set; }

    public string Observacion { get; set; } = null!;

    public DateTime FechaRegistro { get; set; }

    public DateTime FechaModificacion { get; set; }

    public decimal Capital { get; set; }

    public decimal Interes { get; set; }

    public decimal IdRenovacion { get; set; }

    public virtual TblEstado IdEstadoNavigation { get; set; } = null!;

    public virtual TblSolicitudcab IdSolicitudCabNavigation { get; set; } = null!;

    public virtual ICollection<TblCobro> TblCobros { get; set; } = new List<TblCobro>();
}
