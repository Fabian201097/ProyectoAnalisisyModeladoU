using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("CitaId", "FechaCambio", Name = "IX_HistorialEstadoCita_Cita")]
public partial class HistorialEstadoCitum
{
    [Key]
    public long HistorialEstadoCitaId { get; set; }

    public long CitaId { get; set; }

    public byte EstadoCitaId { get; set; }

    [Precision(0)]
    public DateTime FechaCambio { get; set; }

    [StringLength(450)]
    public string? UsuarioId { get; set; }

    [StringLength(500)]
    public string? Observacion { get; set; }

    [ForeignKey("CitaId")]
    [InverseProperty("HistorialEstadoCita")]
    public virtual Citum Cita { get; set; } = null!;

    [ForeignKey("EstadoCitaId")]
    [InverseProperty("HistorialEstadoCita")]
    public virtual EstadoCitum EstadoCita { get; set; } = null!;
}
