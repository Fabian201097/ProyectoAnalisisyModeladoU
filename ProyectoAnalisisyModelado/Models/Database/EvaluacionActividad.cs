using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("EvaluacionActividad")]
[Index("FechaEvaluacion", Name = "IX_EvaluacionActividad_Fecha", AllDescending = true)]
[Index("InscripcionActividadId", Name = "UQ_EvaluacionActividad_Inscripcion", IsUnique = true)]
public partial class EvaluacionActividad
{
    [Key]
    public long EvaluacionActividadId { get; set; }

    public long InscripcionActividadId { get; set; }

    public byte Calificacion { get; set; }

    [StringLength(1000)]
    public string? Comentario { get; set; }

    [Precision(0)]
    public DateTime FechaEvaluacion { get; set; }

    [Precision(0)]
    public DateTime? FechaModificacion { get; set; }

    public bool Activo { get; set; }

    [ForeignKey("InscripcionActividadId")]
    [InverseProperty("EvaluacionActividad")]
    public virtual InscripcionActividad InscripcionActividad { get; set; } = null!;
}
