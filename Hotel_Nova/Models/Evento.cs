using System;
using System.Collections.Generic;

namespace Hotel_Nova.Models;

public partial class Evento
{
    public int IdEvento { get; set; }

    public string? NombreEvento { get; set; }

    public int? IdSala { get; set; }

    public int? IdCategoria { get; set; }

    public int? IdUsuario { get; set; }

    public int? CantidadAsistentes { get; set; }

    public string? ConfiguracionSala { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public decimal? Precio { get; set; }

    public virtual Categorium? IdCategoriaNavigation { get; set; }

    public virtual Sala? IdSalaNavigation { get; set; }

    public virtual Usuario? IdUsuarioNavigation { get; set; }
}
