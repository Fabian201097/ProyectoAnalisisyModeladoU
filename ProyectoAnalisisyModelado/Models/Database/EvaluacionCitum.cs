using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("FechaEvaluacion", Name = "IX_EvaluacionCita_Fecha", AllDescending = true)]
[Index("CitaId", Name = "UQ_EvaluacionCita_Cita", IsUnique = true)]
public partial class EvaluacionCitum
{
    [Key]
    public long EvaluacionCitaId { get; set; }

    public long CitaId { get; set; }

    public byte Calificacion { get; set; }

    [StringLength(1000)]
    public string? Comentario { get; set; }

    [Precision(0)]
    public DateTime FechaEvaluacion { get; set; }

    [Precision(0)]
    public DateTime? FechaModificacion { get; set; }

    public bool Activo { get; set; }

    [ForeignKey("CitaId")]
    [InverseProperty("EvaluacionCitum")]
    public virtual Citum Cita { get; set; } = null!;
}
