using System;
using System.Collections.Generic;

namespace WebAPIusuario.Models;

public partial class Usuario
{
    public int Id { get; set; }

    public string Nombres { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string Username { get; set; } = null!;

    public DateTime? FechaCreacion { get; set; }
}
