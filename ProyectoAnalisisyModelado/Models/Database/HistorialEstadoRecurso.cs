using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("HistorialEstadoRecurso")]
[Index("RecursoId", "FechaCambio", Name = "IX_HistorialEstadoRecurso_Recurso")]
public partial class HistorialEstadoRecurso
{
    [Key]
    public long HistorialEstadoRecursoId { get; set; }

    public long RecursoId { get; set; }

    public byte EstadoRecursoId { get; set; }

    [Precision(0)]
    public DateTime FechaCambio { get; set; }

    [StringLength(450)]
    public string? UsuarioId { get; set; }

    [StringLength(1000)]
    public string? Observacion { get; set; }

    [ForeignKey("EstadoRecursoId")]
    [InverseProperty("HistorialEstadoRecursos")]
    public virtual EstadoRecurso EstadoRecurso { get; set; } = null!;

    [ForeignKey("RecursoId")]
    [InverseProperty("HistorialEstadoRecursos")]
    public virtual Recurso Recurso { get; set; } = null!;
}
