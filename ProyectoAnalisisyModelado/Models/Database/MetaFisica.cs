using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoAnalisisyModelado.Models.Database;

[Table("MetaFisica")]
[Index("ClienteId", "EstadoMetaFisicaId", Name = "IX_MetaFisica_Cliente_Estado")]
public partial class MetaFisica
{
    [Key]
    public long MetaFisicaId { get; set; }

    public int ClienteId { get; set; }

    public short TipoMedicionFisicaId { get; set; }

    public byte EstadoMetaFisicaId { get; set; }

    [Column(TypeName = "decimal(10, 3)")]
    public decimal ValorObjetivo { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaObjetivo { get; set; }

    public DateOnly? FechaCumplimiento { get; set; }

    [StringLength(450)]
    public string? UsuarioId { get; set; }

    [StringLength(500)]
    public string? Observacion { get; set; }

    [Precision(0)]
    public DateTime FechaCreacion { get; set; }

    [ForeignKey("ClienteId")]
    [InverseProperty("MetaFisicas")]
    public virtual Cliente Cliente { get; set; } = null!;

    [ForeignKey("EstadoMetaFisicaId")]
    [InverseProperty("MetaFisicas")]
    public virtual EstadoMetaFisica EstadoMetaFisica { get; set; } = null!;

    [ForeignKey("TipoMedicionFisicaId")]
    [InverseProperty("MetaFisicas")]
    public virtual TipoMedicionFisica TipoMedicionFisica { get; set; } = null!;
}
