using System;
using System.Collections.Generic;

namespace WebAppHr2.Models;

public partial class Perfil
{
    public int IdPerfil { get; set; }

    public string NombrePerfil { get; set; } = null!;

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
