using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("EstadoRecurso")]
[Index("Codigo", Name = "UQ_EstadoRecurso_Codigo", IsUnique = true)]
[Index("Nombre", Name = "UQ_EstadoRecurso_Nombre", IsUnique = true)]
public partial class EstadoRecurso
{
    [Key]
    public byte EstadoRecursoId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Codigo { get; set; } = null!;

    [StringLength(60)]
    public string Nombre { get; set; } = null!;

    public bool EsEstadoFinal { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("EstadoRecurso")]
    public virtual ICollection<HistorialEstadoRecurso> HistorialEstadoRecursos { get; set; } = new List<HistorialEstadoRecurso>();

    [InverseProperty("EstadoRecurso")]
    public virtual ICollection<Recurso> Recursos { get; set; } = new List<Recurso>();
}
