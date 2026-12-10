using System;
using System.Collections.Generic;

namespace WebApiPrestamoSalas.Models;

public partial class TblSolicitudcab
{
    public int Id { get; set; }

    public int IdPersona { get; set; }

    public decimal Monto { get; set; }

    public int Plazo { get; set; }

    public int IdTipoPlazo { get; set; }

    public decimal PorcentajeInteres { get; set; }

    public DateTime Fecha { get; set; }

    public string Observación { get; set; } = null!;

    public int IdEstado { get; set; }

    public DateTime FechaRegistro { get; set; }

    public DateTime FechaModificacion { get; set; }

    public int IdProcedenciaCapital { get; set; }

    public virtual TblEstado IdEstadoNavigation { get; set; } = null!;

    public virtual TblPersona IdPersonaNavigation { get; set; } = null!;

    public virtual TblProcedenciaCapital IdProcedenciaCapitalNavigation { get; set; } = null!;

    public virtual TblTipoPlazo IdTipoPlazoNavigation { get; set; } = null!;

    public virtual ICollection<TblSolicitudDet> TblSolicitudDets { get; set; } = new List<TblSolicitudDet>();
}
