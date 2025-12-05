using System;
using System.Collections.Generic;

namespace WebAppHr2.Models;

public partial class Instructor
{
    public int Id { get; set; }

    public string? Nombre { get; set; }

    public string? Correo { get; set; }

    public string? Contrasena { get; set; }

    public int? IdUsuario { get; set; }

    public string? Certificados { get; set; }

    public string? Especialidad { get; set; }

    public virtual Usuario? IdUsuarioNavigation { get; set; }

    public virtual ICollection<Programacion> Programacions { get; set; } = new List<Programacion>();
}
