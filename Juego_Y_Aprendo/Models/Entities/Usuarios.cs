using System;
using System.Collections.Generic;

namespace Juego_Y_Aprendo.Models.Entities;

public partial class Usuarios
{
    public int IdUsuario { get; set; }

    public string NombreCompleto { get; set; } = null!;

    public string CorreoElectronico { get; set; } = null!;

    public string Contrasena { get; set; } = null!;

    public DateTime? FechaRegistro { get; set; }
}
