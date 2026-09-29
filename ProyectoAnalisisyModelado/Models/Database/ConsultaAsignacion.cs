using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("ConsultaAsignacion")]
[Index("ColaboradorId", "FechaFin", "FechaAsignacion", Name = "IX_ConsultaAsignacion_Colaborador")]
[Index("ConsultaId", "FechaAsignacion", Name = "IX_ConsultaAsignacion_Consulta_Fecha")]
public partial class ConsultaAsignacion
{
    [Key]
    public long ConsultaAsignacionId { get; set; }

    public long ConsultaId { get; set; }

    public int ColaboradorId { get; set; }

    [Precision(0)]
    public DateTime FechaAsignacion { get; set; }

    [Precision(0)]
    public DateTime? FechaFin { get; set; }

    [StringLength(450)]
    public string? UsuarioId { get; set; }

    [ForeignKey("ColaboradorId")]
    [InverseProperty("ConsultaAsignacions")]
    public virtual Colaborador Colaborador { get; set; } = null!;

    [ForeignKey("ConsultaId")]
    [InverseProperty("ConsultaAsignacion")]
    public virtual Consultum Consulta { get; set; } = null!;
}
