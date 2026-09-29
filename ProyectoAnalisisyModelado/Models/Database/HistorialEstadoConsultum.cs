using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("ConsultaId", "FechaCambio", Name = "IX_HistorialEstadoConsulta_Consulta")]
public partial class HistorialEstadoConsultum
{
    [Key]
    public long HistorialEstadoConsultaId { get; set; }

    public long ConsultaId { get; set; }

    public byte EstadoConsultaId { get; set; }

    [Precision(0)]
    public DateTime FechaCambio { get; set; }

    [StringLength(450)]
    public string? UsuarioId { get; set; }

    [StringLength(500)]
    public string? Observacion { get; set; }

    [ForeignKey("ConsultaId")]
    [InverseProperty("HistorialEstadoConsulta")]
    public virtual Consultum Consulta { get; set; } = null!;

    [ForeignKey("EstadoConsultaId")]
    [InverseProperty("HistorialEstadoConsulta")]
    public virtual EstadoConsultum EstadoConsulta { get; set; } = null!;
}
