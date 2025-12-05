using System;
using System.Collections.Generic;

namespace WebAppHr2.Models;

public partial class Administrador
{
    public int IdAdministrador { get; set; }

    public string? Area { get; set; }

    public int? IdUsuario { get; set; }

    public virtual Usuario? IdUsuarioNavigation { get; set; }
}
