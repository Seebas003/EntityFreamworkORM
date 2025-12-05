using System;
using System.Collections.Generic;

namespace WebAppHr2.Models;

public partial class Aprendiz
{
    public int IdAprendiz { get; set; }

    public string? FichaFormacion { get; set; }

    public string? ProgramaFormacion { get; set; }

    public int? IdUsuario { get; set; }

    public int? IdFicha { get; set; }

    public virtual Ficha? IdFichaNavigation { get; set; }

    public virtual Usuario? IdUsuarioNavigation { get; set; }
}
