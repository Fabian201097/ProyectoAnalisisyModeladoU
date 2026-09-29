using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Index("Entidad", "RegistroId", "FechaEvento", Name = "IX_Auditoria_Entidad_Registro", IsDescending = new[] { false, false, true })]
[Index("FechaEvento", Name = "IX_Auditoria_Fecha", AllDescending = true)]
[Index("PersonaId", Name = "IX_Auditoria_PersonaId")]
[Index("UsuarioId", "FechaEvento", Name = "IX_Auditoria_Usuario_Fecha", IsDescending = new[] { false, true })]
public partial class Auditorium
{
    [Key]
    public long AuditoriaId { get; set; }

    public byte TipoAccionAuditoriaId { get; set; }

    public string? UsuarioId { get; set; }

    [StringLength(100)]
    public string Entidad { get; set; } = null!;

    [StringLength(100)]
    public string? RegistroId { get; set; }

    public string? DatosAnteriores { get; set; }

    public string? DatosNuevos { get; set; }

    [Column("DireccionIP")]
    [StringLength(45)]
    [Unicode(false)]
    public string? DireccionIp { get; set; }

    [StringLength(1000)]
    public string? Observacion { get; set; }

    [Precision(0)]
    public DateTime FechaEvento { get; set; }

    public int? PersonaId { get; set; }

    [ForeignKey("PersonaId")]
    [InverseProperty("Auditoria")]
    public virtual Persona? Persona { get; set; }

    [ForeignKey("TipoAccionAuditoriaId")]
    [InverseProperty("Auditoria")]
    public virtual TipoAccionAuditorium TipoAccionAuditoria { get; set; } = null!;
}
