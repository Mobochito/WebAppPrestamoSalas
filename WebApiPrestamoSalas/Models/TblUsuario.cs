using System;
using System.Collections.Generic;

namespace WebApiPrestamoSalas.Models;

public partial class TblUsuario
{
    public int Id { get; set; }

    public string Usuario { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Contrasenia { get; set; } = null!;

    public DateTime FechaRegistro { get; set; }

    public DateTime FechaModificacion { get; set; }
}
