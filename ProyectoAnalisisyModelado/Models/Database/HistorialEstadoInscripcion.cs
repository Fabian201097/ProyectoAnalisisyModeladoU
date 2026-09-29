using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("HistorialEstadoInscripcion")]
[Index("InscripcionActividadId", "FechaCambio", Name = "IX_HistorialEstadoInscripcion_Inscripcion")]
public partial class HistorialEstadoInscripcion
{
    [Key]
    public long HistorialEstadoInscripcionId { get; set; }

    public long InscripcionActividadId { get; set; }

    public byte EstadoInscripcionActividadId { get; set; }

    [Precision(0)]
    public DateTime FechaCambio { get; set; }

    [StringLength(450)]
    public string? UsuarioId { get; set; }

    [StringLength(500)]
    public string? Observacion { get; set; }

    [ForeignKey("EstadoInscripcionActividadId")]
    [InverseProperty("HistorialEstadoInscripcions")]
    public virtual EstadoInscripcionActividad EstadoInscripcionActividad { get; set; } = null!;

    [ForeignKey("InscripcionActividadId")]
    [InverseProperty("HistorialEstadoInscripcions")]
    public virtual InscripcionActividad InscripcionActividad { get; set; } = null!;
}
