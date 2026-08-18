using System;
using System.Collections.Generic;

namespace Hotel_Nova.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string? Nombre { get; set; }

    public string? Apellido { get; set; }

    public string? Telefono { get; set; }

    public string? Correo { get; set; }

    public string? Rango { get; set; }

    public virtual ICollection<Evento> Eventos { get; set; } = new List<Evento>();
}
