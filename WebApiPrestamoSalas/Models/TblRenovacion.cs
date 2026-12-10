using System;
using System.Collections.Generic;

namespace WebApiPrestamoSalas.Models;

public partial class TblRenovacion
{
    public int Id { get; set; }

    public int IdSolicitudCab { get; set; }

    public int Plazo { get; set; }

    public int IdTipoPlazo { get; set; }

    public DateTime FechaRegistro { get; set; }

    public string Observacion { get; set; } = null!;

    public virtual TblTipoPlazo IdTipoPlazoNavigation { get; set; } = null!;
}
