using System;
using System.Collections.Generic;

namespace WebAppHr2.Models;

public partial class MensajeGrupo
{
    public long IdMensaje { get; set; }

    public string? Ficha { get; set; }

    public int IdEmisor { get; set; }

    public string? Mensaje { get; set; }

    public string? NombreArchivo { get; set; }

    public DateTime FechaEnvio { get; set; }

    public string? NombreEmisor { get; set; }

    public string? RolEmisor { get; set; }

    public virtual Usuario IdEmisorNavigation { get; set; } = null!;
}
