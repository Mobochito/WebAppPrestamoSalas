using System;
using System.Collections.Generic;

namespace WebApiPrestamoSalas.Models;

public partial class TblCobro
{
    public int Id { get; set; }

    public int IdSolicitudDet { get; set; }

    public int IdSolicitudCab { get; set; }

    public decimal Monto { get; set; }

    public DateTime Fecha { get; set; }

    public string Observación { get; set; } = null!;

    public DateTime FechaRegistro { get; set; }

    public decimal MontoPorMora { get; set; }

    public decimal DiasPorMora { get; set; }

    public virtual TblSolicitudDet IdSolicitudDetNavigation { get; set; } = null!;
}
