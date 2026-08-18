using System;
using System.Collections.Generic;

namespace Hotel_Nova.Models;

public partial class Sala
{
    public int IdSala { get; set; }

    public string? NombreSala { get; set; }

    public string? Espacio { get; set; }

    public decimal? PrecioHora { get; set; }

    public int? Teatro { get; set; }

    public int? Recepcion { get; set; }

    public int? Banquete { get; set; }

    public int? SalonDeClases { get; set; }

    public int? FormaU { get; set; }

    public int? Cuadrado { get; set; }

    public bool? Disponibilidad { get; set; }

    public virtual ICollection<Evento> Eventos { get; set; } = new List<Evento>();
}
