using System;
using System.Collections.Generic;

namespace WebAppHr2.Models;

public partial class Ficha
{
    public int Id { get; set; }

    public string FichaFormacion { get; set; } = null!;

    public string? ProgramaFormacion { get; set; }

    public string? Jornada { get; set; }

    public virtual ICollection<Aprendiz> Aprendizs { get; set; } = new List<Aprendiz>();
}
