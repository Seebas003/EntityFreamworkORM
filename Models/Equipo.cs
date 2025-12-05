using System;
using System.Collections.Generic;

namespace WebAppHr2.Models;

public partial class Equipo
{
    public int IdEquipo { get; set; }

    public int? Estado { get; set; }

    public string MarcaModelo { get; set; } = null!;

    public string NumeroSerie { get; set; } = null!;

    public string TipoEquipo { get; set; } = null!;

    public int IdUsuario { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
