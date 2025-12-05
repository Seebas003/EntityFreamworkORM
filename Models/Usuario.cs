 using System;
using System.Collections.Generic;

namespace WebAppHr2.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string NombreUsuario { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string? NoDocumento { get; set; }

    public string PassUsuario { get; set; } = null!;

    public int? IdPerfil { get; set; }

    public int? Estado { get; set; }

    public string? Nombres { get; set; }

    public string? Apellidos { get; set; }

    public virtual ICollection<Administrador> Administradors { get; set; } = new List<Administrador>();

    public virtual ICollection<Aprendiz> Aprendizs { get; set; } = new List<Aprendiz>();

    public virtual ICollection<Equipo> Equipos { get; set; } = new List<Equipo>();

    public virtual Perfil? IdPerfilNavigation { get; set; }

    public virtual ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();

    public virtual ICollection<MensajeGrupo> MensajeGrupos { get; set; } = new List<MensajeGrupo>();
}
