using System;
using System.Collections.Generic;

namespace WebAppHr2.Models;

public partial class Programacion
{
    public long Id { get; set; }

    public string? Aula { get; set; }

    public string? Curso { get; set; }

    public string? Dia { get; set; }

    public string? HoraInicio { get; set; }

    public string? HoraFin { get; set; }

    public string? NombreFicha { get; set; }

    public string? Trimestre { get; set; }

    public int? InstructorId { get; set; }

    public virtual Instructor? Instructor { get; set; }
}
