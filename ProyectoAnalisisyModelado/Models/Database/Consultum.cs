using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("ClienteId", "FechaCreacion", Name = "IX_Consulta_Cliente_Fecha", IsDescending = new[] { false, true })]
[Index("EstadoConsultaId", "FechaCreacion", Name = "IX_Consulta_Estado_Fecha")]
public partial class Consultum
{
    [Key]
    public long ConsultaId { get; set; }

    public int ClienteId { get; set; }

    public byte EstadoConsultaId { get; set; }

    [StringLength(150)]
    public string Asunto { get; set; } = null!;

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [Precision(0)]
    public DateTime? FechaCierre { get; set; }

    [ForeignKey("ClienteId")]
    [InverseProperty("Consulta")]
    public virtual Cliente Cliente { get; set; } = null!;

    [InverseProperty("Consulta")]
    public virtual ConsultaAsignacion? ConsultaAsignacion { get; set; }

    [ForeignKey("EstadoConsultaId")]
    [InverseProperty("Consulta")]
    public virtual EstadoConsultum EstadoConsulta { get; set; } = null!;

    [InverseProperty("Consulta")]
    public virtual ICollection<HistorialEstadoConsultum> HistorialEstadoConsulta { get; set; } = new List<HistorialEstadoConsultum>();

    [InverseProperty("Consulta")]
    public virtual ICollection<MensajeConsultum> MensajeConsulta { get; set; } = new List<MensajeConsultum>();
}
