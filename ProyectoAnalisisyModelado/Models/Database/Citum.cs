using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("ClienteId", "FechaHoraInicio", Name = "IX_Cita_Cliente_Fecha")]
[Index("ColaboradorId", "FechaHoraInicio", Name = "IX_Cita_Colaborador_Fecha")]
[Index("EstadoCitaId", "FechaHoraInicio", Name = "IX_Cita_Estado_Fecha")]
public partial class Citum
{
    [Key]
    public long CitaId { get; set; }

    public int ClienteId { get; set; }

    public int ColaboradorId { get; set; }

    public int ServicioId { get; set; }

    public byte EstadoCitaId { get; set; }

    [Precision(0)]
    public DateTime FechaHoraInicio { get; set; }

    [Precision(0)]
    public DateTime FechaHoraFin { get; set; }

    [StringLength(500)]
    public string? ObservacionCliente { get; set; }

    [StringLength(500)]
    public string? MotivoCancelacion { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [Precision(0)]
    public DateTime? FechaModificacion { get; set; }

    [ForeignKey("ClienteId")]
    [InverseProperty("Cita")]
    public virtual Cliente Cliente { get; set; } = null!;

    [ForeignKey("ColaboradorId, ServicioId")]
    [InverseProperty("Cita")]
    public virtual ColaboradorServicio ColaboradorServicio { get; set; } = null!;

    [ForeignKey("EstadoCitaId")]
    [InverseProperty("Cita")]
    public virtual EstadoCitum EstadoCita { get; set; } = null!;

    [InverseProperty("Cita")]
    public virtual EvaluacionCitum? EvaluacionCitum { get; set; }

    [InverseProperty("Cita")]
    public virtual ICollection<HistorialEstadoCitum> HistorialEstadoCita { get; set; } = new List<HistorialEstadoCitum>();
}
